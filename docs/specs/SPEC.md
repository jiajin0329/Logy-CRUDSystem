# Logy-CRUDSystem 第一階段需求與架構設計規格 v1.0

| 項目 | 基準 |
| --- | --- |
| 階段 | Phase 1 · MVP |
| 需求狀態 | 已確認，21 / 21 個議題已定案 |
| 實作起點 | 開發準備。v1.0 定案時尚未建立正式程式碼、資料庫或測試 |
| 驗收起點 | 0 / 25。完成條件見第 4 節 |
| 執行方式 | 先讀 [AGENTS.md 的目標與範圍](../../AGENTS.md#1-目標與範圍)，依本文件第 1 節的規則及第 3 節的順序實作，以 [AGENTS.md 的建置與驗證指令](../../AGENTS.md#10-建置migration-與驗證指令) 驗證，並記錄本文件第 4 節的驗收結果 |

## 1. Phase 1 實作規則

- 以 `Logy-CRUDSystem.sln` 作為建置入口。維持四個正式專案（Domain、Application、Infrastructure、Web）與兩個測試專案（UnitTests、IntegrationTests），以 C#、.NET 10 開發。共用編譯設定位於 `Directory.Build.props`，NuGet 套件版本集中在 `Directory.Packages.props`。
- 修改前先定位責任層。領域規則放 Domain，服務與契約放 Application，EF Core 10 與 SQL Server 放 Infrastructure，MVC、Razor 及 ViewModel 放 Web。依 [AGENTS.md 第 3 節](../../AGENTS.md#3-solution-與專案依賴) 檢查專案參考。
- 新增或修改 ToDo 流程時，沿用 `TodoController`、`TodoService` 與通用 CRUD 流程。通用類別保持可重用。Entity、DTO 與 ViewModel 分開並手動映射。
- 寫入操作由 Service 呼叫 Unit of Work 提交。Repository 與 Unit of Work 共用 Scoped DbContext。建立及修改時間由通用服務透過 `TimeProvider` 取得。
- Migration 手動套用。整合測試只使用獨立 SQL Server 測試資料庫。連線憑證透過 User Secrets 或環境變數提供。
- 程式識別字用英文，註解與介面文字用繁體中文。命名、縮排、編譯與 XML 文件遵循 [AGENTS.md 第 9 節](../../AGENTS.md#9-開發規範與測試)。
- 從 [第 3 節的實作順序](#3-實作順序與交付物) 選取對應步驟，依 [AGENTS.md 第 10 節](../../AGENTS.md#10-建置migration-與驗證指令) 的指令驗證。完成回報引用 [第 4 節驗收清單](#4-第一階段驗收清單) 的 `AC-01` 至 `AC-25` 編號，勾選已有驗證結果的項目。

## 2. 領域模型與資料表

`TodoItem` 繼承 `BaseEntity`，對應 SQL Server 的 `TodoItems`。共用欄位的型別與維護規則見 [AGENTS.md 的 BaseEntity 定義](../../AGENTS.md#5-baseentity)。下表列出 `TodoItems` 的專屬欄位。使用 EF Core Fluent API 定義資料表、主鍵、型別、長度與可空性。

| 宣告位置 | 欄位 | C# 型別 | SQL Server 型別 | 允許 NULL | 規則 |
| --- | --- | --- | --- | --- | --- |
| TodoItem | Title | `string` | `nvarchar(200)` | 否 | 必填，1 至 200 字元，拒絕純空白 |
| TodoItem | Description | `string?` | `nvarchar(2000)` | 是 | 選填，最多 2,000 字元 |
| TodoItem | Status | `TodoStatus` | `int` | 否 | 僅接受下表四值，預設為 `NotStarted` |

| C# 列舉成員 | 持久化整數 | 顯示名稱 |
| --- | ---: | --- |
| `NotStarted` | 0 | 未開始 |
| `InProgress` | 1 | 處理中 |
| `InReview` | 2 | 確認中 |
| `Completed` | 3 | 已完成 |

任意兩種有效狀態可直接互轉，包括從「已完成」改回「未開始」。在伺服器端驗證輸入及領域規則。

## 3. 實作順序與交付物

下表是開發順序。可隨各階段建立對應測試。各階段的實作與驗收進度，以實際產物、測試及操作結果記錄。

| 步驟 | Codex 任務 | 可檢查的產物或結果 |
| ---: | --- | --- |
| 1 | 建立 Solution、四個正式專案（Domain、Application、Infrastructure、Web）、兩個測試專案（UnitTests、IntegrationTests）及 [AGENTS.md 第 3 節](../../AGENTS.md#3-solution-與專案依賴) 的參考關係。加入共用設定、套件集中管理、SDK 設定與 Git 忽略規則 | `dotnet sln Logy-CRUDSystem.sln list` 列出六個專案，還原與建置成功 |
| 2 | 實作 `BaseEntity`、`TodoItem`、`TodoStatus` 與領域驗證 | 依 [BaseEntity 定義](../../AGENTS.md#5-baseentity) 與本文件第 2 節檢查型別、合法值與邊界 |
| 3 | 建立三個 Application 契約、通用服務、DTO 與 `TodoService` | 五種流程可由替身 Repository、Unit of Work 與可控制的時間來源驗證 |
| 4 | 實作 `AppDbContext`、Fluent API、Generic Repository、Unit of Work 與 Infrastructure DI | Repository 與 Unit of Work 在同一 scope 使用同一個 DbContext |
| 5 | 設定 SQL Server、連線來源及初始 Migration。提供 EF CLI 可載入的 Web 啟動設定 | 在指定的空白開發資料庫手動套用 Migration，產生本文件第 2 節所述的資料表，包含繼承的共用欄位 |
| 6 | 完成 `TodoController`、五個 ViewModel 與五個 Razor 頁面。接上 DI、路由、輸入驗證、安全性、日誌與全域錯誤處理 | 從首頁完成一筆待辦的建立、查看、修改及確認刪除 |
| 7 | 補齊 [AGENTS.md 第 9 節](../../AGENTS.md#9-開發規範與測試) 的單元測試與 SQL Server 整合測試 | 兩個測試專案（UnitTests、IntegrationTests）均有實際執行的案例，分別記錄結果 |
| 8 | 完成第 4 節驗收及 README | README 可供另一位開發者重現 SDK 與套件還原、Secrets 設定、Migration、HTTPS 啟動及獨立資料庫測試 |

## 4. 第一階段驗收清單

每個編號對應 v1.0 的一項驗收。只有實際取得預期結果後才勾選，可引用對應測試名稱、指令結果或手動觀察。缺少 SQL Server 等執行條件時，記錄受影響的項目與原因。

### 專案環境

- [ ] **AC-01 還原**　Solution 的六個專案均能還原 NuGet 套件。
- [ ] **AC-02 建置**　Solution 建置成功，編譯警告視為錯誤的設定已啟用。
- [ ] **AC-03 Migration**　在指定的空白 SQL Server 資料庫手動套用初始 Migration，得到第 2 節的 `TodoItems` 結構且沒有 Seed Data。
- [ ] **AC-04 啟動**　Web 可透過 HTTPS 啟動，開啟根路徑可看到繁體中文待辦列表。

### CRUD 功能

- [ ] **AC-05 新增**　只填合法標題即可新增。未指定狀態時為「未開始」。成功後重新導向並顯示結果。
- [ ] **AC-06 列表**　建立兩筆時間不同的資料，較新的排在前面。清單顯示標題、狀態、建立時間、操作及正確筆數。
- [ ] **AC-07 詳細資料**　從列表進入指定項目的詳細頁，顯示該筆內容與時間。
- [ ] **AC-08 編輯**　更改標題、說明及狀態後可讀回結果。先後儲存同一筆資料時，保留最後一次成功儲存的內容。
- [ ] **AC-09 狀態切換**　四個列舉值均可由其他任一有效狀態直接切換並保存。包含「已完成」回到「未開始」。
- [ ] **AC-10 刪除**　進入或離開確認頁仍保留資料。確認 POST 後提示成功，清單及資料表均無該筆資料。
- [ ] **AC-11 持久化**　新增待辦後重新啟動 Web，使用同一資料庫仍可讀取該筆資料。

### 資料驗證與安全性

- [ ] **AC-12 輸入驗證**　新增及修改都拒絕空白標題、201 字元標題、2,001 字元說明及未定義狀態。200 字元標題、2,000 字元說明或空說明可儲存。失敗時保留表單值、顯示錯誤且無資料變更。
- [ ] **AC-13 查無資料**　不存在的有效 Guid 用於 Details、Edit、Delete 時得到 HTTP 404。資料於表單送出前已刪除時，Edit、Delete 的 POST 亦得到 404。
- [ ] **AC-14 系統時間**　驗證建立時的 UTC 建立時間與空修改時間。更新後只改變修改時間，畫面以 UTC+8 及 `yyyy-MM-dd HH:mm:ss` 顯示。
- [ ] **AC-15 CSRF**　所有寫入表單具有 Anti-Forgery Token。缺少或使用無效 Token 的 POST 被拒絕，資料未變動。
- [ ] **AC-16 XSS**　在標題或說明中儲存含 HTML 標記的文字，於列表及相關頁面依欄位呈現為文字。
- [ ] **AC-17 Overposting**　提交表單可編輯欄位以外的 Id、CreatedAt、UpdatedAt，不會改變指定目標或覆寫系統維護的值。
- [ ] **AC-18 敏感資訊**　檢查版本控制中的設定及測試檔，無密碼或含憑證的連線字串。可用 User Secrets 或環境變數啟動及測試。

### 架構品質

- [ ] **AC-19 依賴方向**　逐一核對 Domain、Application、Infrastructure 與 Web 的專案參考是否符合 [AGENTS.md 第 3 節](../../AGENTS.md#3-solution-與專案依賴)。Controller 經由應用服務操作。
- [ ] **AC-20 Generic Repository**　通用實作只依賴 `TEntity : BaseEntity`，無 ToDo 專屬邏輯，無 EF 查詢型別外洩，提交由 Unit of Work 負責。
- [ ] **AC-21 Generic Service**　`TodoService` 複用通用五項流程，透過映射及驗證擴充點提供專屬行為。基底類別無 ToDo 專屬邏輯。
- [ ] **AC-22 型別分離**　Entity、三個 DTO、五個 ViewModel 各負其責，GET 與 POST 流程均使用手動映射。
- [ ] **AC-23 EF Core 隔離**　Domain 與 Application 的專案、公開契約及程式碼均無 EF Core 直接依賴。
- [ ] **AC-24 單元測試**　執行 UnitTests，全數通過，涵蓋 [AGENTS.md 第 9 節](../../AGENTS.md#9-開發規範與測試) 的五個單元受測範圍。
- [ ] **AC-25 整合測試**　以獨立 SQL Server 執行 IntegrationTests，全數通過，涵蓋 Repository、Unit of Work、EF Core 映射與 SQL Server 約束。
