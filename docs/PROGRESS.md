# Phase 1 實作進度

## 目前進度與下一步

| 交接項目 | 目前紀錄 |
| --- | --- |
| 目前里程碑 | M4 網頁畫面已完成。下一個里程碑為 M5 網頁互動。 |
| 上次完成 | 首頁已接至 Todo/Index。已透過 HTTPS 核對列表、詳細資料、新增、編輯與刪除確認頁，包含空列表與有資料的列表。 |
| 尚待驗收 | 新增、修改、刪除的 POST、表單驗證、安全性與 Controller 測試待 M5。AC-18 的整體設定檢查待 M6。 |
| 下一步 | 在 TodoController 實作 Create、Edit、Delete 的 POST，先走通只填標題的新增流程，驗證重新導向與 TempData 中文提示，再依 SPEC 第 3 節 M5 完成其餘操作與 Controller 測試。 |

各里程碑的交付內容見 [SPEC.md 第 3 節](specs/SPEC.md#3-實作順序與交付物)，正式驗收結果見[第 4 節](specs/SPEC.md#4-第一階段驗收清單)。

## 各里程碑紀錄

| 里程碑 | 狀態 | 已驗證的工作與結果 |
| --- | --- | --- |
| M1 專案可建置 | 已完成 | `dotnet --version` 回傳 `10.0.403`，`dotnet sln Logy-CRUDSystem.sln list` 列出四個正式專案與兩個測試專案。`dotnet restore Logy-CRUDSystem.sln` 還原全部六個專案（AC-01），`dotnet build Logy-CRUDSystem.sln --no-restore` 成功，0 個警告、0 個錯誤（AC-02）。逐一用 `dotnet msbuild -getProperty:TargetFramework,Nullable,ImplicitUsings,TreatWarningsAsErrors,ManagePackageVersionsCentrally -getItem:ProjectReference` 核對六個專案的共用設定與四個正式專案的直接參考方向（AC-19 部分）。搬移的 MVC 範本產生 `Logy.CRUDSystem.Web.styles.css`，既有預設路由為 `Home/Index`。 |
| M2 資料庫結構 | 已完成 | 在 SQL Server 開發資料庫 `Logy.CRUDSystem` 套用 `20261211174116_InitialCreate`。六個欄位、主鍵均符合規格，初始待辦為 0 筆（AC-03）。 |
| M3 後端 CRUD | 已完成 | AC-20、AC-21、AC-23、AC-25 通過。實際指令與測試證據見下方 M3 紀錄。 |
| M4 網頁畫面 | 已完成 | AC-04、AC-06、AC-07、AC-14 通過。五頁的實際觀察見下方 M4 紀錄。 |
| M5 網頁互動 | 待實作 | — |
| M6 整體交付 | 待實作 | — |

M1 執行 `dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build`，VSTest 載入測試組件，回報目前沒有測試案例。單元與 SQL Server 整合測試的驗收依後續里程碑執行。

### M2 驗證紀錄

- `dotnet restore Logy-CRUDSystem.sln` 成功。產生 Migration 後執行 `dotnet build Logy-CRUDSystem.sln --no-restore -m:1 -p:UseSharedCompilation=false`，六個專案建置成功，0 個警告、0 個錯誤。
- EF Core 與 `dotnet-ef` 均為 `10.0.15`。以不含憑證的臨時設計階段連線設定執行 `dotnet ef dbcontext info`，確認 Web 能載入 `AppDbContext` 與 `Microsoft.EntityFrameworkCore.SqlServer`。執行下列指令產生初始 Migration。

```sh
dotnet ef migrations add InitialCreate --no-build --project src/Logy.CRUDSystem.Infrastructure --startup-project src/Logy.CRUDSystem.Web --context AppDbContext --output-dir Persistence/Migrations -- --environment Development
```

- AC-03 在套用前透過 `sys.objects` 確認開發資料庫 `Logy.CRUDSystem` 的使用者資料表等物件數為 0。執行下列指令後，`dbo.__EFMigrationsHistory` 記錄 `20261211174116_InitialCreate`，EF Core 版本為 `10.0.15`。

```sh
dotnet ef database update 20261211174116_InitialCreate --no-build --project src/Logy.CRUDSystem.Infrastructure --startup-project src/Logy.CRUDSystem.Web --context AppDbContext -- --environment Development
```

- 查詢 `sys.columns` 確認 `Id uniqueidentifier`、`Title nvarchar(200)`、`Status int`、`CreatedAt datetimeoffset` 為 NOT NULL；`Description nvarchar(2000)` 與 `UpdatedAt datetimeoffset` 可為 NULL。`sys.indexes` 與 `sys.index_columns` 顯示唯一的主鍵欄位為 `Id`。`SELECT COUNT_BIG(*) FROM dbo.TodoItems` 回傳 0，AC-03 通過。
- AC-18 的開發連線已移至 Web User Secrets 的 `ConnectionStrings:DefaultConnection`，並移除 `appsettings.json` 中原有的連線憑證。已透過 Web 的 Development 設定成功執行上述 Migration。

### M3 驗證紀錄

- `dotnet restore Logy-CRUDSystem.sln --disable-parallel -m:1` 成功。`dotnet build Logy-CRUDSystem.sln --no-restore -m:1 -p:UseSharedCompilation=false` 建置六個專案，0 個警告、0 個錯誤。
- `dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build` 通過 35 個案例，0 個失敗、0 個略過。`TodoItemTests` 驗證產生的 Id、預設狀態、長度邊界及非法狀態。`TodoServiceTests` 透過 NSubstitute 與固定 UTC 時間驗證五項通用流程、列表順序、完整讀取映射、查無資料及提交次數。寫入失敗的例外傳回呼叫端（AC-21、AC-24 後端部分）。
- `UpdateSupportsEveryTransitionAndPreservesSystemFieldsAsync` 通過全部 16 組狀態組合，修改後保留 Id 與建立時間。`CreateWithTitleOnlyAddsThenCommitsOnceAsync` 驗證初始修改時間為空。`InvalidInputReportsFieldAndLeavesEntityUntouchedAsync` 涵蓋新增及更新失敗時的欄位錯誤、原始值與零提交，搭配邊界成功案例驗證 200／2,000 字元及空說明。三個 DTO 分別處理讀取、新增及修改（AC-09、AC-12、AC-14、AC-22 後端部分）。
- 分別對 Domain 與 Application 執行 `dotnet list <專案> package --include-transitive --no-restore`，兩者均無 NuGet 套件。檢查這兩層的程式碼與專案檔，均無 EF Core 或 EF 查詢型別。通用 Repository 僅以 BaseEntity 約束實體，公開契約回傳已具體化集合或實體（AC-20、AC-23）。
- 依使用者指定，以本機 SQL Server 的 `Logy.CRUDSystem` 作為測試庫；測試專案由自己的 User Secrets 讀取 `ConnectionStrings:TestConnection`。首次缺少測試設定時明確回報缺少的鍵。設定後執行 `dotnet test tests/Logy.CRUDSystem.IntegrationTests/Logy.CRUDSystem.IntegrationTests.csproj --no-build`，5 個案例全部通過，0 個略過（AC-25）。
- 測試啟動時以 `MigrateAsync` 確認 Migration 已套用。`RepositoryWritesBecomeVisibleInNewScopeOnlyAfterCommitAsync` 從新 scope 驗證新增、更新、刪除在提交前後的可見性，三次提交各回傳 1，確認同一 scope 的 Repository 與 Unit of Work 共用變更追蹤。另以 SQL 讀回「確認中」的整數值 2（AC-20、AC-25）。
- `MigratedTableHasExpectedColumnTypesLengthsNullabilityAndPrimaryKeyAsync` 從系統目錄比對六個欄位與主鍵。`DatabaseEnforcesRequiredTitleAndStringLengthsAsync` 在交易內直接送出 NULL 標題、201 字元標題與 2,001 字元說明，三次均得到對應的 SQL Server 約束錯誤（AC-25）。

### M4 驗證紀錄

- `dotnet build Logy-CRUDSystem.sln --no-restore -m:1 -p:UseSharedCompilation=false` 建置六個專案，0 個警告、0 個錯誤。`dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build` 通過 35 個既有單元測試，0 個失敗、0 個略過。
- 預設 HTTPS 連接埠 7235 已被占用，以 `dotnet run --no-build --project src/Logy.CRUDSystem.Web --launch-profile https -- --urls https://localhost:17235` 啟動本次建置。在瀏覽器開啟根路徑，顯示繁體中文「待辦事項」、「共 0 筆」、「目前沒有待辦事項。」及「新增」（AC-04）。
- 使用本機 SQL Server 測試庫與兩筆暫時資料核對非空頁面。驗收結束後依本次 Id 與標題清除，實際清除 2 筆。

| 頁面 | HTTPS 畫面觀察 |
| --- | --- |
| 列表 | 從空列表加入驗收資料後顯示「共 2 筆」。較新的「整理交接清單」（確認中，2026-12-11 01:23:45）排在「核對會議紀錄」（未開始，2026-12-10 23:12:34）之前。兩列都有詳細資料、編輯與刪除連結（AC-06）。 |
| 詳細資料 | 從列表分別進入兩筆資料。交接清單的說明為「確認本週待交接的項目。」，狀態為「確認中」。建立／修改時間從 UTC 的 12 月 10 日 17:23:45／19:34:56 轉為 2026-12-11 01:23:45／03:34:56。另一筆的空說明與空修改時間分別顯示「未填寫」與「尚未修改」（AC-07，與 M3 系統時間測試共同完成 AC-14）。 |
| 新增 | 標題與說明為空，有「新增」送出按鈕。狀態選單依序為未開始、處理中、確認中、已完成，預選未開始（AC-05、AC-09 畫面部分）。 |
| 編輯 | 開啟交接清單後，標題、說明皆帶入該筆內容，狀態預選「確認中」，有「儲存」按鈕（AC-08、AC-09 畫面部分）。 |
| 刪除確認 | 獨立頁顯示「整理交接清單」、狀態、無法復原的提示與「確認刪除」按鈕。按「取消」返回列表，仍顯示原來的兩筆（AC-10 畫面與取消部分）。 |

五個 GET 頁面各有專用 ViewModel。Controller 經由 Application 服務讀取，明確選取各頁欄位（AC-19、AC-22 的讀取部分）。POST 映射、驗證與 Controller 單元測試接續於 M5。
