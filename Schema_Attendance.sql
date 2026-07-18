-- ============================================================================
--  差勤系統資料庫架構（SQL Server 版本，依 attendance_schema.sql 之請假管理範疇轉譯）
--  範疇：組織架構、員工資料、假別、特休年資級距、假別額度、國定假日、
--        請假申請、通用簽核流程、系統帳號。不含班別/打卡/加班/補休(不在本次範疇)。
--  取代原 Schema_Leave.sql 所建立的舊資料表，不影響既有 Blog/User 展示用資料表。
-- ============================================================================

-- ---------------------------------------------------------------------------
-- 0. 清除舊版請假系統物件（依外鍵相依順序）
-- ---------------------------------------------------------------------------
IF OBJECT_ID('dbo.v_leave_balance_summary','V') IS NOT NULL DROP VIEW dbo.v_leave_balance_summary;
IF OBJECT_ID('dbo.approval_tasks','U') IS NOT NULL DROP TABLE dbo.approval_tasks;
IF OBJECT_ID('dbo.approval_flow_steps','U') IS NOT NULL DROP TABLE dbo.approval_flow_steps;
IF OBJECT_ID('dbo.approval_flows','U') IS NOT NULL DROP TABLE dbo.approval_flows;
IF OBJECT_ID('dbo.leave_requests','U') IS NOT NULL DROP TABLE dbo.leave_requests;
IF OBJECT_ID('dbo.leave_balances','U') IS NOT NULL DROP TABLE dbo.leave_balances;
IF OBJECT_ID('dbo.user_accounts','U') IS NOT NULL DROP TABLE dbo.user_accounts;
IF OBJECT_ID('dbo.holidays','U') IS NOT NULL DROP TABLE dbo.holidays;
IF OBJECT_ID('dbo.annual_leave_rules','U') IS NOT NULL DROP TABLE dbo.annual_leave_rules;
IF OBJECT_ID('dbo.leave_types','U') IS NOT NULL DROP TABLE dbo.leave_types;
IF OBJECT_ID('dbo.fk_dept_manager','F') IS NOT NULL ALTER TABLE dbo.departments DROP CONSTRAINT fk_dept_manager;
IF OBJECT_ID('dbo.employees','U') IS NOT NULL DROP TABLE dbo.employees;
IF OBJECT_ID('dbo.positions','U') IS NOT NULL DROP TABLE dbo.positions;
IF OBJECT_ID('dbo.departments','U') IS NOT NULL DROP TABLE dbo.departments;

-- 前一版(Schema_Leave.sql)遺留的物件（注意相依順序：Notification 先於 LeaveRequest，
-- 並先打斷 Department<->Employee 的循環外鍵才能各自刪除）
IF OBJECT_ID('dbo.Notification','U') IS NOT NULL DROP TABLE dbo.Notification;
IF OBJECT_ID('dbo.LeaveRequest','U') IS NOT NULL DROP TABLE dbo.LeaveRequest;
IF OBJECT_ID('dbo.LeaveQuota','U') IS NOT NULL DROP TABLE dbo.LeaveQuota;
IF OBJECT_ID('dbo.LeaveType','U') IS NOT NULL DROP TABLE dbo.LeaveType;
IF OBJECT_ID('dbo.FK_Department_Manager','F') IS NOT NULL ALTER TABLE dbo.Department DROP CONSTRAINT FK_Department_Manager;
IF OBJECT_ID('dbo.Employee','U') IS NOT NULL DROP TABLE dbo.Employee;
IF OBJECT_ID('dbo.Department','U') IS NOT NULL DROP TABLE dbo.Department;
IF OBJECT_ID('dbo.Holiday','U') IS NOT NULL DROP TABLE dbo.Holiday;
GO

-- ---------------------------------------------------------------------------
-- 1. 組織架構
-- ---------------------------------------------------------------------------

CREATE TABLE departments (
    dept_id         INT IDENTITY(1,1) PRIMARY KEY,
    dept_code       NVARCHAR(20)  NOT NULL,
    dept_name       NVARCHAR(100) NOT NULL,
    parent_dept_id  INT NULL,
    manager_emp_id  INT NULL,
    sort_order      INT NOT NULL DEFAULT 0,
    is_active       BIT NOT NULL DEFAULT 1,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    updated_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT uq_dept_code UNIQUE (dept_code),
    CONSTRAINT fk_dept_parent FOREIGN KEY (parent_dept_id) REFERENCES departments(dept_id)
);

CREATE TABLE positions (
    position_id     INT IDENTITY(1,1) PRIMARY KEY,
    position_code   NVARCHAR(20)  NOT NULL,
    position_name   NVARCHAR(100) NOT NULL,
    position_level  INT NOT NULL DEFAULT 0,
    is_active       BIT NOT NULL DEFAULT 1,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT uq_position_code UNIQUE (position_code)
);

-- ---------------------------------------------------------------------------
-- 2. 員工資料
-- ---------------------------------------------------------------------------

CREATE TABLE employees (
    emp_id              INT IDENTITY(1,1) PRIMARY KEY,
    emp_no              NVARCHAR(20) NOT NULL,
    full_name           NVARCHAR(50) NOT NULL,
    gender              NVARCHAR(10) NULL CHECK (gender IN ('M','F','other')),
    birth_date          DATE NULL,

    dept_id             INT NULL,
    position_id         INT NULL,
    direct_manager_id   INT NULL,

    hire_date           DATE NOT NULL,
    seniority_base_date DATE NULL,
    resign_date         DATE NULL,

    employment_type     NVARCHAR(20) NOT NULL DEFAULT 'full_time'
                         CHECK (employment_type IN ('full_time','part_time','contract','dispatch','intern')),
    leave_year_basis    NVARCHAR(20) NOT NULL DEFAULT 'anniversary'
                         CHECK (leave_year_basis IN ('anniversary','calendar','fiscal','custom')),
    weekly_work_hours   DECIMAL(4,1) NOT NULL DEFAULT 40.0,

    email               NVARCHAR(100) NULL,
    mobile              NVARCHAR(30)  NULL,

    emp_status          NVARCHAR(20) NOT NULL DEFAULT 'active'
                         CHECK (emp_status IN ('active','probation','unpaid_leave','suspended','resigned')),

    created_at          DATETIME NOT NULL DEFAULT GETDATE(),
    updated_at          DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT uq_emp_no UNIQUE (emp_no),
    CONSTRAINT fk_emp_dept     FOREIGN KEY (dept_id)     REFERENCES departments(dept_id),
    CONSTRAINT fk_emp_position FOREIGN KEY (position_id) REFERENCES positions(position_id),
    CONSTRAINT fk_emp_manager  FOREIGN KEY (direct_manager_id) REFERENCES employees(emp_id)
);

ALTER TABLE departments
    ADD CONSTRAINT fk_dept_manager FOREIGN KEY (manager_emp_id) REFERENCES employees(emp_id);

CREATE INDEX idx_emp_dept   ON employees(dept_id);
CREATE INDEX idx_emp_status ON employees(emp_status);
CREATE INDEX idx_emp_hire   ON employees(hire_date);

-- ---------------------------------------------------------------------------
-- 3. 假別定義
-- ---------------------------------------------------------------------------

CREATE TABLE leave_types (
    leave_type_id   INT IDENTITY(1,1) PRIMARY KEY,
    leave_code      NVARCHAR(30) NOT NULL,
    leave_name      NVARCHAR(50) NOT NULL,

    pay_rate        DECIMAL(4,2) NOT NULL DEFAULT 1.00,

    quota_basis     NVARCHAR(20) NOT NULL DEFAULT 'annual'
                    CHECK (quota_basis IN ('annual','per_month','per_event','by_seniority','unlimited')),
    annual_quota_days DECIMAL(5,1) NULL,

    min_unit        NVARCHAR(10) NOT NULL DEFAULT 'hour' CHECK (min_unit IN ('hour','half_day','day')),

    gender_limit    NVARCHAR(10) NOT NULL DEFAULT 'all' CHECK (gender_limit IN ('all','M','F')),
    require_proof   BIT NOT NULL DEFAULT 0,

    counts_toward_personal  BIT NOT NULL DEFAULT 0,
    counts_toward_sick      BIT NOT NULL DEFAULT 0,
    affects_full_attendance BIT NOT NULL DEFAULT 1,
    allow_negative_balance  BIT NOT NULL DEFAULT 0,

    legal_basis     NVARCHAR(120) NULL,
    sort_order      INT NOT NULL DEFAULT 0,
    is_active       BIT NOT NULL DEFAULT 1,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT uq_leave_code UNIQUE (leave_code)
);

-- ---------------------------------------------------------------------------
-- 4. 特休年資級距（勞基法第38條）
-- ---------------------------------------------------------------------------

CREATE TABLE annual_leave_rules (
    rule_id                INT IDENTITY(1,1) PRIMARY KEY,
    seniority_min_months    SMALLINT NOT NULL,
    seniority_max_months    SMALLINT NULL,
    entitled_days           DECIMAL(4,1) NOT NULL,
    note                    NVARCHAR(120) NULL,
    CONSTRAINT uq_alr_range UNIQUE (seniority_min_months)
);

-- ---------------------------------------------------------------------------
-- 5. 假別額度／餘額（以小時為基本單位）
-- ---------------------------------------------------------------------------

CREATE TABLE leave_balances (
    balance_id      BIGINT IDENTITY(1,1) PRIMARY KEY,
    emp_id          INT NOT NULL,
    leave_type_id   INT NOT NULL,
    period_year     SMALLINT NOT NULL,

    entitled_hours  DECIMAL(7,2) NOT NULL DEFAULT 0,
    carried_hours   DECIMAL(7,2) NOT NULL DEFAULT 0,
    used_hours      DECIMAL(7,2) NOT NULL DEFAULT 0,
    pending_hours   DECIMAL(7,2) NOT NULL DEFAULT 0,
    expired_hours   DECIMAL(7,2) NOT NULL DEFAULT 0,
    paid_out_hours  DECIMAL(7,2) NOT NULL DEFAULT 0,

    valid_from      DATE NULL,
    valid_until     DATE NULL,

    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    updated_at      DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT uq_balance UNIQUE (emp_id, leave_type_id, period_year),
    CONSTRAINT fk_bal_emp  FOREIGN KEY (emp_id)        REFERENCES employees(emp_id),
    CONSTRAINT fk_bal_type FOREIGN KEY (leave_type_id) REFERENCES leave_types(leave_type_id)
);

-- ---------------------------------------------------------------------------
-- 6. 國定假日
-- ---------------------------------------------------------------------------

CREATE TABLE holidays (
    holiday_id      INT IDENTITY(1,1) PRIMARY KEY,
    holiday_date    DATE NOT NULL,
    holiday_name    NVARCHAR(50) NOT NULL,
    day_type        NVARCHAR(20) NOT NULL DEFAULT 'national_holiday'
                    CHECK (day_type IN ('national_holiday','make_up_workday','company_holiday')),
    is_paid         BIT NOT NULL DEFAULT 1,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT uq_holiday_date UNIQUE (holiday_date)
);

-- ---------------------------------------------------------------------------
-- 7. 請假申請
-- ---------------------------------------------------------------------------

CREATE TABLE leave_requests (
    leave_request_id BIGINT IDENTITY(1,1) PRIMARY KEY,
    request_no      NVARCHAR(30) NOT NULL,
    emp_id          INT NOT NULL,
    leave_type_id   INT NOT NULL,

    start_datetime  DATETIME NOT NULL,
    end_datetime    DATETIME NOT NULL,
    total_hours     DECIMAL(6,2) NOT NULL,
    total_days      DECIMAL(5,2) NULL,

    reason          NVARCHAR(500) NULL,
    bereavement_relation NVARCHAR(30) NULL
                    CHECK (bereavement_relation IN ('parent_spouse','grandparent_child_inlaw','sibling_greatgrandparent')),
    proof_file_url  NVARCHAR(255) NULL,
    deputy_emp_id   INT NULL,

    approval_status NVARCHAR(20) NOT NULL DEFAULT 'pending'
                    CHECK (approval_status IN ('draft','pending','approved','rejected','cancelled','withdrawn')),
    applied_at      DATETIME NOT NULL DEFAULT GETDATE(),
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    updated_at      DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT uq_leave_no UNIQUE (request_no),
    CONSTRAINT fk_leave_emp    FOREIGN KEY (emp_id)        REFERENCES employees(emp_id),
    CONSTRAINT fk_leave_type   FOREIGN KEY (leave_type_id) REFERENCES leave_types(leave_type_id),
    CONSTRAINT fk_leave_deputy FOREIGN KEY (deputy_emp_id) REFERENCES employees(emp_id),
    CONSTRAINT chk_leave_time  CHECK (end_datetime > start_datetime)
);

CREATE INDEX idx_leave_emp_date ON leave_requests(emp_id, start_datetime);
CREATE INDEX idx_leave_status   ON leave_requests(approval_status);

-- ---------------------------------------------------------------------------
-- 8. 簽核流程（通用，本次僅套用於請假 form_type='leave'）
-- ---------------------------------------------------------------------------

CREATE TABLE approval_flows (
    flow_id         INT IDENTITY(1,1) PRIMARY KEY,
    flow_name       NVARCHAR(50) NOT NULL,
    form_type       NVARCHAR(20) NOT NULL CHECK (form_type IN ('leave','overtime','clock_amend')),
    dept_id         INT NULL,
    is_active       BIT NOT NULL DEFAULT 1,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT fk_flow_dept FOREIGN KEY (dept_id) REFERENCES departments(dept_id)
);

CREATE TABLE approval_flow_steps (
    step_id         INT IDENTITY(1,1) PRIMARY KEY,
    flow_id         INT NOT NULL,
    step_order      INT NOT NULL,
    approver_type   NVARCHAR(20) NOT NULL
                    CHECK (approver_type IN ('direct_manager','dept_manager','specific_employee','position_level','hr')),
    approver_emp_id INT NULL,
    approver_position_level INT NULL,
    condition_min_hours DECIMAL(6,2) NULL,
    CONSTRAINT fk_step_flow FOREIGN KEY (flow_id) REFERENCES approval_flows(flow_id),
    CONSTRAINT fk_step_emp  FOREIGN KEY (approver_emp_id) REFERENCES employees(emp_id),
    CONSTRAINT uq_step UNIQUE (flow_id, step_order)
);

CREATE TABLE approval_tasks (
    task_id         BIGINT IDENTITY(1,1) PRIMARY KEY,
    form_type       NVARCHAR(20) NOT NULL CHECK (form_type IN ('leave','overtime','clock_amend')),
    form_id         BIGINT NOT NULL,
    step_order      INT NOT NULL,
    approver_emp_id INT NOT NULL,
    action          NVARCHAR(20) NOT NULL DEFAULT 'pending' CHECK (action IN ('pending','approved','rejected','returned')),
    comment         NVARCHAR(300) NULL,
    acted_at        DATETIME NULL,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT fk_task_approver FOREIGN KEY (approver_emp_id) REFERENCES employees(emp_id)
);

CREATE INDEX idx_task_form     ON approval_tasks(form_type, form_id);
CREATE INDEX idx_task_approver ON approval_tasks(approver_emp_id, action);

-- ---------------------------------------------------------------------------
-- 9. 系統帳號
-- ---------------------------------------------------------------------------

CREATE TABLE user_accounts (
    user_id         INT IDENTITY(1,1) PRIMARY KEY,
    emp_id          INT NOT NULL,
    username        NVARCHAR(50)  NOT NULL,
    password_hash   NVARCHAR(255) NOT NULL,
    role            NVARCHAR(20) NOT NULL DEFAULT 'employee' CHECK (role IN ('employee','manager','hr','admin')),
    is_active       BIT NOT NULL DEFAULT 1,
    last_login_at   DATETIME NULL,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT uq_username UNIQUE (username),
    CONSTRAINT uq_user_emp UNIQUE (emp_id),
    CONSTRAINT fk_user_emp FOREIGN KEY (emp_id) REFERENCES employees(emp_id)
);
GO

-- ============================================================================
-- 10. 種子資料
-- ============================================================================

INSERT INTO departments (dept_code, dept_name) VALUES (N'ENG', N'電力工程部'), (N'IT', N'資訊部');

INSERT INTO positions (position_code, position_name, position_level) VALUES
('STAFF', N'一般員',   1),
('SUPV',  N'課長',     2),
('MGR',   N'經理',     3),
('HRSPC', N'人資專員', 2);

-- emp_id 依插入順序為 1~9（資料表為全新建立）
INSERT INTO employees (emp_no, full_name, gender, dept_id, position_id, hire_date, employment_type, email, emp_status) VALUES
('A01', N'系統管理員', 'M', NULL, NULL, '2010-01-01', 'full_time', 'admin@power.com.tw',    'active'),  -- 1
('H01', N'林人資',     'F', NULL, 4,    '2015-01-01', 'full_time', 'hr01@power.com.tw',     'active'),  -- 2
('M01', N'王經理',     'M', 1,    3,    '2012-03-01', 'full_time', 'manager1@power.com.tw', 'active'),  -- 3
('M02', N'林經理',     'F', 2,    3,    '2013-05-15', 'full_time', 'manager2@power.com.tw', 'active'),  -- 4
('E01', N'陳新人',     'M', 1,    1,    '2026-01-01', 'full_time', 'emp01@power.com.tw',    'active'),  -- 5
('E02', N'張一年',     'F', 1,    1,    '2025-06-01', 'full_time', 'emp02@power.com.tw',    'active'),  -- 6
('E03', N'李三年',     'M', 2,    1,    '2023-01-01', 'full_time', 'emp03@power.com.tw',    'active'),  -- 7
('E04', N'黃六年',     'F', 2,    1,    '2020-01-01', 'full_time', 'emp04@power.com.tw',    'active'),  -- 8
('E05', N'吳資深',     'M', 1,    2,    '2014-01-01', 'full_time', 'emp05@power.com.tw',    'active'); -- 9

UPDATE departments SET manager_emp_id = 3 WHERE dept_id = 1;
UPDATE departments SET manager_emp_id = 4 WHERE dept_id = 2;

UPDATE employees SET direct_manager_id = 3 WHERE emp_id IN (5, 6, 9);
UPDATE employees SET direct_manager_id = 4 WHERE emp_id IN (7, 8);

-- 種子帳號密碼皆為 Passw0rd!（僅供開發/測試使用，正式環境請重設）
INSERT INTO user_accounts (emp_id, username, password_hash, role) VALUES
(1, 'admin',    'GKqKJCTl8+/UG2etG2tQZA==:4o4QD0b+IFZMJ7IU/Raxh5gWlCn8A9WuigMgsGgFnJg=', 'admin'),
(2, 'hr01',     'rhC43E96dShrRXKUrvd7Yw==:tomMLk4+/lxKL/PEAJBVYjLouliyAGugNPx7RcpOqUU=', 'hr'),
(3, 'manager1', '1/6BuNnivyPYN9IfCbl7rw==:toi53mfeVw9end/mlyNwrrZlqMildTWFXsh8LrZAlDM=', 'manager'),
(4, 'manager2', 'h+xHTyYQBkdD49a9pC4jmg==:4HTD1JzQqx4vnwP+0f24Oa5ferr9YqlHmc29860rNSM=', 'manager'),
(5, 'emp01',    'ln9KwZeJbE17STsMtcql7w==:6zHT967CLoF4MPVVdVmJ5MlyGNlsNEmptt7m6HznTIg=', 'employee'),
(6, 'emp02',    'gRVL2I5LK51Q/1S98W/RzA==:CD6IjCoV56CtJbEQyxDZMjPO+euZvyNbcr3oO+vLAZU=', 'employee'),
(7, 'emp03',    'x5qihM4xqxJslB5ZHn9vWA==:SBaCktlAwxyDeD7pOZbzsWpuYHxkv/xlmANPetqquJM=', 'employee'),
(8, 'emp04',    'IGeXiOcm6Yx9BVDcoFZ9ww==:hx1nHGKjMLd7alQwlcF2pww4X3tt5oYWV3XwukiHErs=', 'employee'),
(9, 'emp05',    'yihrEwYKRW+KScW20E4ZoQ==:eH5OD32D9lCWxI5ZciMAcjLNTywNj6GEIzzbTBMQtsg=', 'employee');

-- 特休年資級距（勞基法38條）
INSERT INTO annual_leave_rules (seniority_min_months, seniority_max_months, entitled_days, note) VALUES
(6,  12,   3.0, N'六個月以上一年未滿'),
(12, 24,   7.0, N'一年以上二年未滿'),
(24, 36,  10.0, N'二年以上三年未滿'),
(36, 60,  14.0, N'三年以上五年未滿'),
(60, 120, 15.0, N'五年以上十年未滿'),
(120, NULL, 15.0, N'十年以上：每滿一年加一日，加至30日為止(加給部分由程式計算)');

-- 假別
INSERT INTO leave_types
(leave_code, leave_name, pay_rate, quota_basis, annual_quota_days, min_unit, gender_limit,
 require_proof, counts_toward_personal, counts_toward_sick, affects_full_attendance, legal_basis) VALUES
('annual',       N'特別休假',         1.00, 'by_seniority', NULL, 'hour', 'all', 0, 0, 0, 0, N'勞基法第38條'),
('personal',     N'事假',             0.00, 'annual',       14.0, 'hour', 'all', 0, 0, 0, 1, N'勞工請假規則第7條'),
('sick',         N'普通傷病假',       0.50, 'annual',       30.0, 'hour', 'all', 0, 0, 0, 1, N'勞工請假規則第4條'),
('sick_hosp',    N'住院傷病假',       0.50, 'annual',       NULL, 'hour', 'all', 1, 0, 1, 1, N'勞工請假規則第4條'),
('occ_injury',   N'公傷病假',         1.00, 'unlimited',    NULL, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第6條/勞基法第59條'),
('official',     N'公假',             1.00, 'per_event',    NULL, 'hour', 'all', 0, 0, 0, 0, N'勞工請假規則第8條'),
('marriage',     N'婚假',             1.00, 'per_event',     8.0, 'hour', 'all', 0, 0, 0, 0, N'勞工請假規則第2條'),
('bereave_8',    N'喪假(父母配偶)',   1.00, 'per_event',     8.0, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第3條'),
('bereave_6',    N'喪假(祖父母子女)', 1.00, 'per_event',     6.0, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第3條'),
('bereave_3',    N'喪假(兄弟姊妹)',   1.00, 'per_event',     3.0, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第3條'),
('menstrual',    N'生理假',           0.50, 'per_month',    12.0, 'day',  'F',   0, 0, 1, 0, N'性別平等工作法第14條'),
('maternity',    N'產假',             1.00, 'per_event',    56.0, 'day',  'F',   1, 0, 0, 0, N'性別平等工作法第15條'),
('miscarriage',  N'流產假',           1.00, 'per_event',    28.0, 'day',  'F',   1, 0, 0, 0, N'性別平等工作法第15條'),
('prenatal',     N'產檢假',           1.00, 'per_event',     7.0, 'hour', 'F',   1, 0, 0, 0, N'性別平等工作法第15條'),
('paternity',    N'陪產檢及陪產假',   1.00, 'per_event',     7.0, 'hour', 'M',   1, 0, 0, 0, N'性別平等工作法第15條'),
('pregnancy_rest',N'安胎休養',        0.50, 'annual',       NULL, 'hour', 'F',   1, 0, 1, 1, N'併入住院傷病假計算'),
('family_care',  N'家庭照顧假',       0.00, 'annual',        7.0, 'hour', 'all', 0, 1, 0, 1, N'性別平等工作法第20條'),
('menstrual_ext',N'未支薪生理假',     0.00, 'per_month',    NULL, 'day',  'F',   0, 0, 0, 0, N'生理假逾病假上限仍應給假但得不給薪'),
('comp_leave',   N'補休',             1.00, 'unlimited',    NULL, 'hour', 'all', 0, 0, 0, 0, N'勞基法第32-1條');

-- 國定假日
INSERT INTO holidays (holiday_date, holiday_name, day_type, is_paid) VALUES
('2026-01-01', N'元旦',       'national_holiday', 1),
('2026-02-28', N'和平紀念日', 'national_holiday', 1),
('2026-04-04', N'兒童節',     'national_holiday', 1),
('2026-10-10', N'國慶日',     'national_holiday', 1);

-- 預設簽核流程（全公司通用：直屬主管 -> 人資）
INSERT INTO approval_flows (flow_name, form_type, dept_id) VALUES (N'預設請假簽核流程', 'leave', NULL);

INSERT INTO approval_flow_steps (flow_id, step_order, approver_type) VALUES
(1, 1, 'direct_manager'),
(1, 2, 'hr');
GO

-- ============================================================================
-- 11. 常用檢視
-- ============================================================================

CREATE VIEW v_leave_balance_summary AS
SELECT
    e.emp_id,
    e.emp_no,
    e.full_name,
    lt.leave_name,
    lb.period_year,
    (lb.entitled_hours + lb.carried_hours) AS total_hours,
    lb.used_hours,
    lb.pending_hours,
    (lb.entitled_hours + lb.carried_hours - lb.used_hours - lb.pending_hours
        - lb.expired_hours - lb.paid_out_hours) AS available_hours
FROM leave_balances lb
JOIN employees   e  ON e.emp_id = lb.emp_id
JOIN leave_types lt ON lt.leave_type_id = lb.leave_type_id
WHERE e.emp_status IN ('active','probation');
GO
