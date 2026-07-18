# 電力公司差勤系統（Leave Management System）

ASP.NET Web Forms（VB.NET, .NET Framework 4.7.2）撰寫的請假管理系統，資料庫為 SQL Server LocalDB。

## 技術棧

- **前端／框架**：ASP.NET Web Forms（Master Page + Content Page），VB.NET
- **資料庫**：SQL Server LocalDB（`(localdb)\MSSQLLocalDB`），純 ADO.NET（`System.Data.SqlClient`），未使用 Entity Framework
- **驗證**：ASP.NET Forms Authentication + 自訂帳號表，密碼為 salted SHA-256
- **開發伺服器**：IIS Express（`https://localhost:44396/`）

## 快速開始

1. 用 Visual Studio 開啟 `LeaveManagementSystem.sln`（或 `LeaveManagementSystem.slnx`）。
2. 在 SQL Server Object Explorer 連線到 `(localdb)\MSSQLLocalDB`，對著 `App_Data\Database1.mdf` 執行 [`Schema_Attendance.sql`](Schema_Attendance.sql)。
   - `Database1.mdf` 是 SQL Server LocalDB 資料檔，因為是二進位檔而**未納入版控**（見 `.gitignore`）。第一次 clone 後請在 `App_Data` 下先建立一個名為 `Database1` 的空資料庫（或附加一個空的 `Database1.mdf`），再執行此腳本。
   - 這支腳本會先移除舊版資料表，再建立目前使用中的所有資料表並灌入種子資料。可重複執行（有 `DROP ... IF EXISTS` 防呆）。
   - 若要重置測試資料，可另外執行 [`Clear_And_Seed_TestData.sql`](Clear_And_Seed_TestData.sql)（只清空並重灌本專案的資料表）。
3. 按 F5（或執行 IIS Express）啟動，瀏覽器會開到 `Login.aspx`。
4. 使用下列種子帳號登入（密碼一律為 `Passw0rd!`）：

   | 帳號 | 角色 | 說明 |
   |---|---|---|
   | `admin` | Admin | 系統管理員，管理組織架構、假別、簽核流程設定 |
   | `hr01` | HR | 人資，負責最終簽核、請假月曆、報表匯出 |
   | `manager1` | Manager | 電力工程部主管 |
   | `manager2` | Manager | 資訊部主管 |
   | `emp01` ~ `emp05` | Employee | 一般員工，到職日各異，用來測試特休年資級距 |

## 角色與權限

系統有 4 種角色，登入後依 `user_accounts.role` 導向不同首頁與導覽列：

| 角色 | 首頁 | 可做的事 |
|---|---|---|
| `employee` | `/Employee/Dashboard.aspx` | 申請請假、查看額度與紀錄、取消待簽核的申請 |
| `manager` | `/Manager/Dashboard.aspx` | 簽核待自己審批的請假（依簽核流程指派） |
| `hr` | `/Hr/Dashboard.aspx` | 最終簽核、公司請假月曆、CSV 報表匯出 |
| `admin` | `/Admin/Dashboard.aspx` | 部門/職位/員工/假別/假日管理、**簽核流程設定** |

**注意**：Admin 預設不會參與請假簽核（種子流程是「直屬主管 → 人資」兩關）。如果要讓 Admin 也簽核，需要到 **Admin → 簽核流程設定** 自行調整流程關卡。

## 專案結構

```
/BLL              業務邏輯：密碼雜湊、特休年資計算、工作日計算
/DAL              資料存取層（純 ADO.NET，每個資料表對應一個 *DAL.vb）
/Models           POCO 模型類別
/Common           BasePage.vb：依角色限制頁面存取的共用基底類別
/Employee /Manager /Hr /Admin
                  依角色分資料夾的頁面，各自繼承對應的 BasePage
SiteMaster.master 共用版面配置與導覽列
Login.aspx        登入頁（唯一允許匿名存取的頁面，見 Web.config）
Schema_Attendance.sql
                  目前使用中的資料庫結構與種子資料
```

### 分層慣例

- 每個 `.aspx` 頁面都有對應的 `.aspx.vb`（程式碼後置）與 `.aspx.designer.vb`（控制項宣告）。**手動建立頁面時三個檔案都要寫**，Visual Studio 不會自動幫忙產生 designer 檔。
- 頁面繼承 `EmployeeBasePage` / `ManagerBasePage` / `HrBasePage` / `AdminBasePage`（定義於 `Common/BasePage.vb`），這些基底類別會在 `OnInit` 檢查登入狀態、還原 Session、並依 `RequiredRole` 檔掉角色不符的存取。
- DAL 方法一律用參數化查詢（`DbHelper.P(...)`），不要手動串接 SQL 字串帶入使用者輸入。

## 請假簽核流程引擎

核心邏輯在 [`DAL/ApprovalDAL.vb`](DAL/ApprovalDAL.vb)，是可設定的多關卡簽核引擎：

- `approval_flows` / `approval_flow_steps`：Admin 可在 **簽核流程設定** 頁面，針對特定部門或「全公司預設」（`dept_id IS NULL`）設定流程與關卡順序。
- 每個關卡的簽核人依 `approver_type` 動態解析：
  - `direct_manager`：申請人的直屬主管（找不到則退回部門主管）
  - `dept_manager`：申請人部門的主管
  - `specific_employee`：固定指定某位員工
  - `position_level`：同部門中職級 ≥ 門檻的員工（找不到則退回 HR）
  - `hr`：任一啟用中的 HR 角色帳號
- 員工送出申請 → `ApprovalDAL.SubmitForApproval` 建立第一關的 `approval_tasks`。
- 簽核人核准 → `ApprovalDAL.Approve` 找下一關並建立新任務；若已是最後一關，將 `leave_requests.approval_status` 設為 `approved`，並把 `leave_balances` 的 `pending_hours` 轉為 `used_hours`。
- 簽核人退回 → `ApprovalDAL.Reject`，並釋放 `pending_hours`。

## 已知踩過的坑（給之後維護者參考）

1. **檔案編碼／亂碼**：所有含中文字的 `.aspx` / `.vb` / `.sql` 檔都必須存成 **UTF-8 with BOM**。沒有 BOM 的話，ASP.NET 頁面編譯器在中文 Windows 上會用系統 ANSI（Big5）解碼原始檔，中文字會變亂碼。用編輯器另存時務必確認有勾選 BOM。
2. **VB 保留字不能當識別字**：`Set`、`Step` 等是 VB 關鍵字，不能用作變數名或參數名（例如不要寫 `Dim set As New HashSet(...)`，也不要寫 `Function Foo(step As ApprovalFlowStep)`）。
3. **GridView 的 `CommandName` 保留字**：`Cancel`、`Edit`、`Delete`、`Insert`、`Page`、`Select`、`Sort`、`Update` 是 GridView 內建的命令名稱，會觸發對應的內建事件（如 `RowCancelingEdit`）而不會進到你寫的 `RowCommand` handler，導致「未處理的事件」例外。自訂按鈕的 `CommandName` 請避開這些字，例如把「取消」寫成 `CancelRequest` 而不是 `Cancel`。
4. **Nullable 比較不能直接拿來做 Boolean lambda 判斷式**：`Nullable(Of Integer) = Integer` 在 VB 會回傳 `Nullable(Of Boolean)`，直接用在 `List.FindAll(Function(x) ... x.SomeNullableId = someValue)` 這種需要 `Boolean` 的地方，如果該筆資料的欄位是 `Nothing`，執行期會丟 `InvalidOperationException`（可為 Null 的物件必須具有值）。務必先 `.HasValue` 再 `.Value =`。
5. **`Database1.mdf` 的位置與連線字串**：資料檔放在 `App_Data\`，`Web.config` 的連線字串用 `AttachDbFilename=|DataDirectory|\Database1.mdf` 相對指向它（`|DataDirectory|` 在 Web 專案會解析為 `App_Data`），這樣換機器也不用改路徑。並用 `Initial Catalog=Database1` 明確命名，避免 LocalDB 的「auto-named database already exists」衝突。
6. **忘記處理登出後瀏覽器快取**：所有繼承 `SecureBasePage` 的頁面都在 `OnInit` 加了 `Cache-Control: no-cache, no-store`，避免登出後按上一頁還看得到已登入的畫面。
7. **多步驟操作沒有交易保護**：`LeaveRequestDAL.Create` → `LeaveBalanceDAL.AddPending` → `ApprovalDAL.SubmitForApproval` 這三步目前**沒有包在同一個交易裡**。如果送出流程中途丟例外（例如簽核流程解析失敗），前面已成功的步驟不會自動回滾，可能產生「已建立但沒有簽核任務」的孤兒請假單。如果要修，可以在 `DbHelper` 加上交易支援，把整個送出流程包起來。

## 建置與測試

```bash
# 從專案根目錄執行（路徑依實際安裝的 VS 版本調整）
"C:\Program Files\Microsoft Visual Studio\<version>\<edition>\MSBuild\Current\Bin\MSBuild.exe" LeaveManagementSystem.vbproj -t:Rebuild -p:Configuration=Debug
```

專案沒有自動化測試專案；目前的驗證方式是手動用種子帳號跑過登入 → 申請 → 主管簽核 → 人資簽核的完整流程。
