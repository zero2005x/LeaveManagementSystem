-- ============================================================================
--  清空並重建完整測試資料（差勤系統）
--  只清除本專案使用中的資料表，不影響既有 Blog/User 展示用資料表。
--  種子帳號密碼皆為 Passw0rd!（全部帳號共用同一組雜湊，僅供測試使用）。
-- ============================================================================

-- ----------------------------------------------------------------------------
-- 第一部分：清空資料（依外鍵相依順序；departments<->employees 為循環外鍵，
-- 需先清空關聯欄位才能刪除）
-- ----------------------------------------------------------------------------

UPDATE departments SET manager_emp_id = NULL WHERE manager_emp_id IS NOT NULL;
UPDATE employees SET direct_manager_id = NULL WHERE direct_manager_id IS NOT NULL;

DELETE FROM approval_tasks;
DELETE FROM approval_flow_steps;
DELETE FROM approval_flows;
DELETE FROM leave_requests;
DELETE FROM leave_balances;
DELETE FROM user_accounts;
DELETE FROM employees;
DELETE FROM positions;
DELETE FROM departments;
DELETE FROM leave_types;
DELETE FROM annual_leave_rules;
DELETE FROM holidays;

DBCC CHECKIDENT ('approval_tasks', RESEED, 0);
DBCC CHECKIDENT ('approval_flow_steps', RESEED, 0);
DBCC CHECKIDENT ('approval_flows', RESEED, 0);
DBCC CHECKIDENT ('leave_requests', RESEED, 0);
DBCC CHECKIDENT ('leave_balances', RESEED, 0);
DBCC CHECKIDENT ('user_accounts', RESEED, 0);
DBCC CHECKIDENT ('employees', RESEED, 0);
DBCC CHECKIDENT ('positions', RESEED, 0);
DBCC CHECKIDENT ('departments', RESEED, 0);
DBCC CHECKIDENT ('leave_types', RESEED, 0);
DBCC CHECKIDENT ('annual_leave_rules', RESEED, 0);
DBCC CHECKIDENT ('holidays', RESEED, 0);
GO

-- ----------------------------------------------------------------------------
-- 第二部分：組織架構
-- ----------------------------------------------------------------------------

INSERT INTO departments (dept_code, dept_name) VALUES
(N'ENG', N'電力工程部'),   -- 1
(N'IT',  N'資訊部'),       -- 2
(N'HR',  N'人資部'),       -- 3
(N'FIN', N'財務部'),       -- 4
(N'SALES', N'業務部');     -- 5

INSERT INTO positions (position_code, position_name, position_level) VALUES
('STAFF', N'一般員', 1),   -- 1
('SUPV',  N'課長',   2),   -- 2
('MGR',   N'經理',   3),   -- 3
('DIR',   N'協理',   4),   -- 4
('HRSPC', N'人資專員', 2); -- 5

-- ----------------------------------------------------------------------------
-- 第三部分：員工資料（emp_id 依插入順序為 1~22，資料表已清空並重設identity）
-- ----------------------------------------------------------------------------

INSERT INTO employees (emp_no, full_name, gender, dept_id, position_id, hire_date, employment_type, email, emp_status, resign_date) VALUES
('A01', N'系統管理員',   'M', NULL, NULL, '2010-01-01', 'full_time', 'admin@power.com.tw',    'active',    NULL),  -- 1
('H01', N'許人資',       'F', 3,    3,    '2011-04-01', 'full_time', 'hr01@power.com.tw',     'active',    NULL),  -- 2  人資部經理
('H02', N'邱小玲',       'F', 3,    5,    '2019-03-01', 'full_time', 'hr02@power.com.tw',     'active',    NULL),  -- 3  人資專員（一般員工）
('M01', N'王經理',       'M', 1,    3,    '2012-03-01', 'full_time', 'manager1@power.com.tw', 'active',    NULL),  -- 4  電力工程部經理
('M02', N'林經理',       'F', 2,    3,    '2013-05-15', 'full_time', 'manager2@power.com.tw', 'active',    NULL),  -- 5  資訊部經理
('M03', N'張經理',       'M', 4,    3,    '2014-07-01', 'full_time', 'manager3@power.com.tw', 'active',    NULL),  -- 6  財務部經理
('M04', N'黃經理',       'F', 5,    3,    '2015-09-01', 'full_time', 'manager4@power.com.tw', 'active',    NULL),  -- 7  業務部經理
('E01', N'陳新人',       'M', 1,    1,    '2026-06-01', 'full_time', 'emp01@power.com.tw',    'active',    NULL),  -- 8
('E02', N'張半年',       'F', 1,    1,    '2025-10-01', 'full_time', 'emp02@power.com.tw',    'active',    NULL),  -- 9
('E03', N'李一年',       'M', 1,    1,    '2025-01-01', 'full_time', 'emp03@power.com.tw',    'active',    NULL),  -- 10
('E04', N'王兩年',       'F', 1,    2,    '2023-06-01', 'full_time', 'emp04@power.com.tw',    'active',    NULL),  -- 11
('E05', N'林四年',       'M', 2,    1,    '2022-01-01', 'full_time', 'emp05@power.com.tw',    'active',    NULL),  -- 12
('E06', N'黃六年',       'F', 2,    1,    '2020-01-01', 'full_time', 'emp06@power.com.tw',    'active',    NULL),  -- 13
('E07', N'吳十年',       'M', 2,    2,    '2016-01-01', 'full_time', 'emp07@power.com.tw',    'active',    NULL),  -- 14
('E08', N'周十五年',     'F', 4,    1,    '2011-01-01', 'full_time', 'emp08@power.com.tw',    'active',    NULL),  -- 15
('E09', N'徐資深',       'M', 4,    2,    '2006-01-01', 'full_time', 'emp09@power.com.tw',    'active',    NULL),  -- 16
('E10', N'鄭超資深',     'F', 5,    1,    '1995-01-01', 'full_time', 'emp10@power.com.tw',    'active',    NULL),  -- 17
('E11', N'蔡小姐',       'F', 5,    1,    '2021-01-01', 'full_time', 'emp11@power.com.tw',    'active',    NULL),  -- 18
('E12', N'郭先生',       'M', 1,    1,    '2021-06-01', 'full_time', 'emp12@power.com.tw',    'active',    NULL),  -- 19
('E13', N'留職停薪員工', 'M', 2,    1,    '2018-01-01', 'full_time', 'emp13@power.com.tw',    'unpaid_leave', NULL), -- 20
('E14', N'已離職員工',   'F', 4,    1,    '2017-01-01', 'full_time', 'emp14@power.com.tw',    'resigned',  '2026-05-31'), -- 21
('E15', N'試用期員工',   'M', 5,    1,    '2026-06-15', 'full_time', 'emp15@power.com.tw',    'probation', NULL);  -- 22

UPDATE departments SET manager_emp_id = 4 WHERE dept_id = 1;  -- 電力工程部 -> M01
UPDATE departments SET manager_emp_id = 5 WHERE dept_id = 2;  -- 資訊部 -> M02
UPDATE departments SET manager_emp_id = 2 WHERE dept_id = 3;  -- 人資部 -> H01
UPDATE departments SET manager_emp_id = 6 WHERE dept_id = 4;  -- 財務部 -> M03
UPDATE departments SET manager_emp_id = 7 WHERE dept_id = 5;  -- 業務部 -> M04

UPDATE employees SET direct_manager_id = 2 WHERE emp_id = 3;                     -- H02 -> H01
UPDATE employees SET direct_manager_id = 4 WHERE emp_id IN (8, 9, 10, 11, 19);   -- E01,E02,E03,E04,E12 -> M01
UPDATE employees SET direct_manager_id = 5 WHERE emp_id IN (12, 13, 14, 20);     -- E05,E06,E07,E13 -> M02
UPDATE employees SET direct_manager_id = 6 WHERE emp_id IN (15, 16, 21);         -- E08,E09,E14 -> M03
UPDATE employees SET direct_manager_id = 7 WHERE emp_id IN (17, 18, 22);         -- E10,E11,E15 -> M04

-- ----------------------------------------------------------------------------
-- 第四部分：系統帳號（全部密碼皆為 Passw0rd!，測試用共用同一組雜湊）
-- ----------------------------------------------------------------------------

DECLARE @Hash NVARCHAR(255) = N'bdVx5GXMVivkGRx23yk8CQ==:iXs1I5JefsJr/dJku4JCDFc8GKA/sbxwUYehLCwMR/g=';

INSERT INTO user_accounts (emp_id, username, password_hash, role, is_active) VALUES
(1,  'admin',    @Hash, 'admin',    1),
(2,  'hr01',     @Hash, 'hr',       1),
(4,  'manager1', @Hash, 'manager',  1),
(5,  'manager2', @Hash, 'manager',  1),
(6,  'manager3', @Hash, 'manager',  1),
(7,  'manager4', @Hash, 'manager',  1),
(8,  'emp01',    @Hash, 'employee', 1),
(9,  'emp02',    @Hash, 'employee', 1),
(10, 'emp03',    @Hash, 'employee', 1),
(11, 'emp04',    @Hash, 'employee', 1),
(12, 'emp05',    @Hash, 'employee', 1),
(13, 'emp06',    @Hash, 'employee', 1),
(14, 'emp07',    @Hash, 'employee', 1),
(15, 'emp08',    @Hash, 'employee', 1),
(16, 'emp09',    @Hash, 'employee', 1),
(17, 'emp10',    @Hash, 'employee', 1),
(18, 'emp11',    @Hash, 'employee', 1),
(19, 'emp12',    @Hash, 'employee', 1),
(20, 'emp13',    @Hash, 'employee', 1),
(21, 'emp14',    @Hash, 'employee', 0),  -- 已離職，帳號停用
(22, 'emp15',    @Hash, 'employee', 1);

-- ----------------------------------------------------------------------------
-- 第五部分：特休年資級距（勞基法38條）
-- ----------------------------------------------------------------------------

INSERT INTO annual_leave_rules (seniority_min_months, seniority_max_months, entitled_days, note) VALUES
(6,  12,   3.0, N'六個月以上一年未滿'),
(12, 24,   7.0, N'一年以上二年未滿'),
(24, 36,  10.0, N'二年以上三年未滿'),
(36, 60,  14.0, N'三年以上五年未滿'),
(60, 120, 15.0, N'五年以上十年未滿'),
(120, NULL, 15.0, N'十年以上：每滿一年加一日，加至30日為止(加給部分由程式計算)');

-- ----------------------------------------------------------------------------
-- 第六部分：假別
-- ----------------------------------------------------------------------------

INSERT INTO leave_types
(leave_code, leave_name, pay_rate, quota_basis, annual_quota_days, min_unit, gender_limit,
 require_proof, counts_toward_personal, counts_toward_sick, affects_full_attendance, legal_basis) VALUES
('annual',       N'特別休假',         1.00, 'by_seniority', NULL, 'hour', 'all', 0, 0, 0, 0, N'勞基法第38條'),  -- 1
('personal',     N'事假',             0.00, 'annual',       14.0, 'hour', 'all', 0, 0, 0, 1, N'勞工請假規則第7條'),  -- 2
('sick',         N'普通傷病假',       0.50, 'annual',       30.0, 'hour', 'all', 0, 0, 0, 1, N'勞工請假規則第4條'),  -- 3
('sick_hosp',    N'住院傷病假',       0.50, 'annual',       NULL, 'hour', 'all', 1, 0, 1, 1, N'勞工請假規則第4條'),  -- 4
('occ_injury',   N'公傷病假',         1.00, 'unlimited',    NULL, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第6條/勞基法第59條'),  -- 5
('official',     N'公假',             1.00, 'per_event',    NULL, 'hour', 'all', 0, 0, 0, 0, N'勞工請假規則第8條'),  -- 6
('marriage',     N'婚假',             1.00, 'per_event',     8.0, 'hour', 'all', 0, 0, 0, 0, N'勞工請假規則第2條'),  -- 7
('bereave_8',    N'喪假(父母配偶)',   1.00, 'per_event',     8.0, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第3條'),  -- 8
('bereave_6',    N'喪假(祖父母子女)', 1.00, 'per_event',     6.0, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第3條'),  -- 9
('bereave_3',    N'喪假(兄弟姊妹)',   1.00, 'per_event',     3.0, 'hour', 'all', 1, 0, 0, 0, N'勞工請假規則第3條'),  -- 10
('menstrual',    N'生理假',           0.50, 'per_month',    12.0, 'day',  'F',   0, 0, 1, 0, N'性別平等工作法第14條'),  -- 11
('maternity',    N'產假',             1.00, 'per_event',    56.0, 'day',  'F',   1, 0, 0, 0, N'性別平等工作法第15條'),  -- 12
('miscarriage',  N'流產假',           1.00, 'per_event',    28.0, 'day',  'F',   1, 0, 0, 0, N'性別平等工作法第15條'),  -- 13
('prenatal',     N'產檢假',           1.00, 'per_event',     7.0, 'hour', 'F',   1, 0, 0, 0, N'性別平等工作法第15條'),  -- 14
('paternity',    N'陪產檢及陪產假',   1.00, 'per_event',     7.0, 'hour', 'M',   1, 0, 0, 0, N'性別平等工作法第15條'),  -- 15
('pregnancy_rest',N'安胎休養',        0.50, 'annual',       NULL, 'hour', 'F',   1, 0, 1, 1, N'併入住院傷病假計算'),  -- 16
('family_care',  N'家庭照顧假',       0.00, 'annual',        7.0, 'hour', 'all', 0, 1, 0, 1, N'性別平等工作法第20條'),  -- 17
('menstrual_ext',N'未支薪生理假',     0.00, 'per_month',    NULL, 'day',  'F',   0, 0, 0, 0, N'生理假逾病假上限仍應給假但得不給薪'),  -- 18
('comp_leave',   N'補休',             1.00, 'unlimited',    NULL, 'hour', 'all', 0, 0, 0, 0, N'勞基法第32-1條');  -- 19

-- ----------------------------------------------------------------------------
-- 第七部分：國定假日
-- ----------------------------------------------------------------------------

INSERT INTO holidays (holiday_date, holiday_name, day_type, is_paid) VALUES
('2026-01-01', N'元旦',       'national_holiday', 1),
('2026-02-16', N'農曆除夕',   'national_holiday', 1),
('2026-02-17', N'春節',       'national_holiday', 1),
('2026-02-28', N'和平紀念日', 'national_holiday', 1),
('2026-04-04', N'兒童節',     'national_holiday', 1),
('2026-06-19', N'端午節',     'national_holiday', 1),
('2026-09-25', N'中秋節',     'national_holiday', 1),
('2026-10-10', N'國慶日',     'national_holiday', 1);

-- ----------------------------------------------------------------------------
-- 第八部分：預設簽核流程（全公司通用：直屬主管 -> 人資）
-- ----------------------------------------------------------------------------

INSERT INTO approval_flows (flow_name, form_type, dept_id) VALUES (N'預設請假簽核流程', 'leave', NULL);  -- flow_id = 1

INSERT INTO approval_flow_steps (flow_id, step_order, approver_type) VALUES
(1, 1, 'direct_manager'),
(1, 2, 'hr');

-- ----------------------------------------------------------------------------
-- 第九部分：假別額度（依人員年資 / 固定額度換算小時，對應下方測試請假單）
-- ----------------------------------------------------------------------------

INSERT INTO leave_balances (emp_id, leave_type_id, period_year, entitled_hours, used_hours, pending_hours) VALUES
(8,  2, 2026, 112, 0, 16),   -- E01 事假：14天=112h，待審 2天=16h
(9,  3, 2026, 240, 0, 8),    -- E02 病假：30天=240h，待人資審 1天=8h
(10, 1, 2026, 56,  16, 0),   -- E03 特休：一年以上二年未滿=7天=56h，已核准 2天=16h
(11, 1, 2026, 112, 0, 0),    -- E04 特休：三年以上五年未滿=14天=112h，已被退回（額度已釋回）
(12, 2, 2026, 112, 8, 0),    -- E05 事假：已核准 1天=8h
(13, 1, 2026, 120, 0, 0),    -- E06 特休：五年以上十年未滿=15天=120h，已取消（額度已釋回）
(14, 3, 2026, 240, 0, 8),    -- E07 病假：待主管審 1天=8h
(15, 1, 2026, 168, 0, 24),   -- E08 特休：十五年年資=21天=168h，待人資審 3天=24h
(16, 7, 2026, 64,  0, 0),    -- E09 婚假：8天=64h，已被人資退回（額度已釋回）
(17, 1, 2026, 240, 40, 0),   -- E10 特休：超資深，年資上限30天=240h，已核准 5天=40h
(18, 14,2026, 56,  0, 8),    -- E11 產檢假：7天=56h，待主管審 1天=8h
(19, 15,2026, 56,  8, 0);    -- E12 陪產檢及陪產假：7天=56h，已核准 1天=8h

-- ----------------------------------------------------------------------------
-- 第十部分：測試請假申請（涵蓋各種簽核狀態）
-- ----------------------------------------------------------------------------

DECLARE @ReqId BIGINT;

-- 1. E01 事假：待主管(M01)簽核
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260801-0001', 8, 2, '2026-08-03', '2026-08-04 23:59:59', 16, 2, N'返鄉辦理個人事務', 'pending');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action) VALUES ('leave', @ReqId, 1, 4, 'pending');

-- 2. E02 病假：主管已核准，待人資(H01)簽核
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260720-0002', 9, 3, '2026-07-20', '2026-07-20 23:59:59', 8, 1, N'感冒發燒', 'pending');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 4, 'approved', N'同意', GETDATE());
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action) VALUES ('leave', @ReqId, 2, 2, 'pending');

-- 3. E03 特休：主管與人資皆已核准
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260615-0003', 10, 1, '2026-06-15', '2026-06-16 23:59:59', 16, 2, N'家庭旅遊', 'approved');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 4, 'approved', N'同意', '2026-06-10');
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 2, 2, 'approved', N'同意', '2026-06-11');

-- 4. E04 特休：主管退回
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260710-0004', 11, 1, '2026-07-10', '2026-07-10 23:59:59', 8, 1, N'臨時休假', 'rejected');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 4, 'rejected', N'當週人力吃緊，請改期', '2026-07-08');

-- 5. E05 事假：主管與人資皆已核准
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260601-0005', 12, 2, '2026-06-01', '2026-06-01 23:59:59', 8, 1, N'搬家', 'approved');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 5, 'approved', N'同意', '2026-05-28');
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 2, 2, 'approved', N'同意', '2026-05-29');

-- 6. E06 特休：員工自行取消
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260725-0006', 13, 1, '2026-07-25', '2026-07-26 23:59:59', 16, 2, N'原訂旅遊', 'cancelled');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, acted_at) VALUES ('leave', @ReqId, 1, 5, 'returned', GETDATE());

-- 7. E07 病假：待主管(M02)簽核
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260810-0007', 14, 3, '2026-08-10', '2026-08-10 23:59:59', 8, 1, N'腸胃炎回診', 'pending');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action) VALUES ('leave', @ReqId, 1, 5, 'pending');

-- 8. E08 特休：主管(M03)已核准，待人資簽核
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260817-0008', 15, 1, '2026-08-17', '2026-08-19 23:59:59', 24, 3, N'安排家族聚會', 'pending');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 6, 'approved', N'同意', GETDATE());
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action) VALUES ('leave', @ReqId, 2, 2, 'pending');

-- 9. E09 婚假：主管已核准，人資退回
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260706-0009', 16, 7, '2026-07-06', '2026-07-15 23:59:59', 64, 8, N'結婚', 'rejected');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 6, 'approved', N'恭喜！同意', '2026-06-25');
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 2, 2, 'rejected', N'結婚證明文件尚未附上，請補件後重新申請', '2026-06-27');

-- 10. E10 特休：主管與人資皆已核准
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260504-0010', 17, 1, '2026-05-04', '2026-05-08 23:59:59', 40, 5, N'年度長假', 'approved');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 7, 'approved', N'同意', '2026-04-20');
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 2, 2, 'approved', N'同意', '2026-04-21');

-- 11. E11 產檢假：待主管(M04)簽核
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260824-0011', 18, 14, '2026-08-24', '2026-08-24 23:59:59', 8, 1, N'產檢回診', 'pending');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action) VALUES ('leave', @ReqId, 1, 7, 'pending');

-- 12. E12 陪產檢及陪產假：主管與人資皆已核准
INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) VALUES
('LV20260622-0012', 19, 15, '2026-06-22', '2026-06-22 23:59:59', 8, 1, N'陪同妻子產檢', 'approved');
SET @ReqId = SCOPE_IDENTITY();
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 1, 4, 'approved', N'同意', '2026-06-18');
INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action, comment, acted_at) VALUES ('leave', @ReqId, 2, 2, 'approved', N'同意', '2026-06-19');

GO
