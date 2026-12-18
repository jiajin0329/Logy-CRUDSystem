# Phase 1 實作進度

## 目前進度與下一步

| 交接項目 | 目前紀錄 |
| --- | --- |
| 目前里程碑 | M6 整體交付已完成，Phase 1 的 AC-01 至 AC-25 全數通過。 |
| 上次完成 | 依 README 還原、建置、在空庫套用 Migration 並驗證 HTTPS 首頁。單元測試通過 42/42，獨立 SQL Server 整合測試通過 5/5，完成 AC-18 設定檢查。 |
| 尚待驗收 | Phase 1 無待驗項目。 |
| 下一步 | 新環境可從 [README](../README.md) 第 1 節依序重現，逐項證據見下方 M6 紀錄。 |

各里程碑的交付內容見 [SPEC.md 第 3 節](specs/SPEC.md#3-實作順序與交付物)，正式驗收結果見[第 4 節](specs/SPEC.md#4-第一階段驗收清單)。

## 各里程碑紀錄

| 里程碑 | 狀態 | 已驗證的工作與結果 |
| --- | --- | --- |
| M1 專案可建置 | 已完成 | `dotnet --version` 回傳 `10.0.403`，`dotnet sln Logy-CRUDSystem.sln list` 列出四個正式專案與兩個測試專案。`dotnet restore Logy-CRUDSystem.sln` 還原全部六個專案（AC-01），`dotnet build Logy-CRUDSystem.sln --no-restore` 成功，0 個警告、0 個錯誤（AC-02）。逐一用 `dotnet msbuild -getProperty:TargetFramework,Nullable,ImplicitUsings,TreatWarningsAsErrors,ManagePackageVersionsCentrally -getItem:ProjectReference` 核對六個專案的共用設定與四個正式專案的直接參考方向（AC-19 部分）。搬移的 MVC 範本產生 `Logy.CRUDSystem.Web.styles.css`，既有預設路由為 `Home/Index`。 |
| M2 資料庫結構 | 已完成 | 在 SQL Server 開發資料庫 `Logy.CRUDSystem` 套用 `20261211174116_InitialCreate`。六個欄位、主鍵均符合規格，初始待辦為 0 筆（AC-03）。 |
| M3 後端 CRUD | 已完成 | AC-20、AC-21、AC-23、AC-25 通過。實際指令與測試證據見下方 M3 紀錄。 |
| M4 網頁畫面 | 已完成 | AC-04、AC-06、AC-07、AC-14 通過。五頁的實際觀察見下方 M4 紀錄。 |
| M5 網頁互動 | 已完成 | AC-05 至 AC-17、AC-19、AC-22、AC-24 均已通過。操作與測試結果見下方 M5 紀錄。 |
| M6 整體交付 | 已完成 | README 重現、獨立資料庫測試與 AC-18 檢查通過，25 項 AC 的證據索引見下方。 |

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

### M5 驗證紀錄

- `dotnet build Logy-CRUDSystem.sln --no-restore -m:1 -p:UseSharedCompilation=false` 建置六個專案，0 個警告、0 個錯誤。`dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build` 通過 42 個案例，0 個失敗、0 個略過，其中 7 個為新增的 `TodoControllerTests` 案例（AC-24）。
- 以測試專案的 `ConnectionStrings:TestConnection` 作為驗收程序的 Web 連線，確認目標為本機 `Logy.CRUDSystem`。執行 `dotnet run --no-build --project src/Logy.CRUDSystem.Web --launch-profile https -- --urls https://localhost:17245`，用保留 Cookie 的 HTTPS 用戶端從首頁進入表單，以實際的 Token、路由及重新導向驗收。
- 從首頁新增，只填標題即可儲存，詳細頁顯示「未開始」與「尚未修改」。停止 Web 程序、以相同設定重新啟動後，仍讀到同一 Id、標題與建立時間。新增、儲存、刪除各自回傳 HTTP 302 至首頁，第一次讀取首頁顯示對應的繁體中文成功提示，再次讀取時提示消失（AC-05、AC-11，列表與詳細頁另見 M4 的 AC-06、AC-07）。
- 開啟同一筆的兩份編輯表單，先後儲存不同標題、說明與狀態，詳細頁顯示最後提交的內容。逐一經由編輯頁儲存、讀回四種狀態的 16 組起訖組合。更新保留建立時間，原本空白的修改時間變為系統時間（AC-08、AC-09、AC-14）。
- 讀取刪除確認頁後返回首頁，仍可查看原資料。確認 POST 後清單已移除該項目。同一 Id 的 Details、Edit、Delete GET，以及持舊表單 Token 的 Edit、Delete POST，分別回傳 404。完成全部操作後，直接查詢 `dbo.TodoItems`，本次三個測試 Id 或唯一標題前綴符合的筆數為 0（AC-10、AC-13）。
- 新增及編輯分別送出純空白標題、201 字元標題、2,001 字元說明、未定義數字及無效文字狀態。各次均回傳 HTTP 200 原表單，保留輸入、顯示欄位錯誤及四個有效選項；無效狀態顯示「請重新選擇狀態」。列表與原資料均未變動。200 字元標題、2,000 字元說明及空說明可儲存並讀回（AC-12）。
- 三個異動表單皆有 Anti-Forgery Token。每個 POST 分別缺少或使用無效 Token，六次均回傳 400，驗收資料維持原值。標題及說明中的 HTML 標記經過輸出編碼，在列表、詳細頁、編輯表單與刪除確認頁依可見欄位呈現為文字（AC-15、AC-16）。
- 新增時夾帶 Id 與兩個時間欄位，實際資料使用新 Id、系統建立時間及空修改時間。編輯時提交另一筆的 Id 與自訂時間，僅路由指定的待辦更新，系統維護的時間正確。刪除時夾帶另一筆 Id，該筆仍可讀取（AC-17）。
- 核對四個正式專案的 `ProjectReference`，符合 AGENTS.md 第 3.2 節。`GetPagesMapServiceDataToPageModelsAsync` 驗證五頁模型，`SuccessfulPostsMapEditableFieldsAndRedirectWithFeedbackAsync` 核對 Controller 傳給應用服務的 DTO、Id、Token 與中文回饋；`ServiceValidationRedisplaysInputWithFieldErrorAsync` 驗證新增及修改的應用服務欄位錯誤可回到原表單（AC-19、AC-22、AC-24）。
- 另以獨立 Web 程序及空白的 DefaultConnection 開啟首頁，得到 HTTP 500、繁體中文錯誤頁、查詢編號與返回列表連結。伺服器的 `ExceptionHandlerMiddleware[1]` 留下例外型別、缺少設定的診斷訊息及堆疊。驗收程序均已關閉。

### M6 驗證紀錄

- 在儲存庫根目錄執行 `dotnet --version` 與 `dotnet ef --version`，分別為 `10.0.403`、`10.0.15`。`dotnet sln Logy-CRUDSystem.sln list` 列出六個專案。`dotnet restore Logy-CRUDSystem.sln -m:1` 成功（本機套件已還原），`dotnet build Logy-CRUDSystem.sln --no-restore -m:1 -p:UseSharedCompilation=false` 成功，0 個警告、0 個錯誤。
- 核對 Web 與 IntegrationTests 各自的 User Secrets 設定鍵。既有兩組設定皆指向規格指定的本機測試庫 `Logy.CRUDSystem`。本次為 Web 程序設定 `ConnectionStrings__DefaultConnection`，指向另一個新建的本機暫時資料庫，整合測試從測試專案的 User Secrets 讀取 `ConnectionStrings:TestConnection`。此次各用不同資料庫，既有連線設定保持原值。
- 依 README 執行 `dotnet ef database update --no-build --project src/Logy.CRUDSystem.Infrastructure --startup-project src/Logy.CRUDSystem.Web --context AppDbContext -- --environment Development`。EF 在新資料庫套用 `20261211174116_InitialCreate`，建立具備六個預期欄位與主鍵的 `TodoItems`，寫入 Migration 歷程。
- `dotnet dev-certs https --check --trust` 確認本機開發憑證受信任。預設連接埠 7235 已有程序使用，依 README 執行 `dotnet run --no-build --project src/Logy.CRUDSystem.Web --launch-profile https -- --urls https://localhost:17246`。保留憑證驗證的 HTTPS GET `/` 得到 200，頁面含「待辦事項」、「共 0 筆」、「目前沒有待辦事項。」與「新增」。驗收後已停止本次 Web 程序並刪除本次新建的空庫。
- `dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build` 通過 42/42。`dotnet test tests/Logy.CRUDSystem.IntegrationTests/Logy.CRUDSystem.IntegrationTests.csproj --no-build` 在指定的本機測試庫通過 5/5。兩組均為 0 失敗、0 略過。
- AC-18 檢查範圍為目前 Git 追蹤的設定與測試檔。以 `git ls-files` 盤點，以 `git grep -IlEi` 篩查密碼、連線字串與私鑰標記，核對兩份 appsettings、launchSettings、專案設定及測試連線建立處。未發現密碼、含憑證的連線字串或受追蹤的秘密檔。測試 fixture 僅從測試設定取得連線，缺少設定即回報錯誤。上述 HTTPS 啟動及整合測試分別驗證環境變數與 User Secrets 兩條路徑。

#### Phase 1 驗收證據索引

| 驗收項目 | 通過證據 |
| --- | --- |
| AC-01 還原、AC-02 建置 | M1 核對共用編譯屬性，M6 重新還原及建置六個專案。 |
| AC-03 Migration、AC-04 啟動 | M2 比對 SQL Server 系統目錄與空表筆數，M6 重建空庫並透過 HTTPS 讀取繁體中文首頁。 |
| AC-05 新增、AC-06 列表、AC-07 詳細資料 | M5 只填標題成功新增並重新導向，M4 以兩筆資料核對排序、總數及各自的詳細內容。 |
| AC-08 編輯、AC-09 狀態切換 | M5 儲存兩份編輯表單後讀回最後一次內容，16 組狀態起訖均可儲存。 |
| AC-10 刪除、AC-11 持久化 | M4、M5 記錄取消保留、確認後實體刪除，以及重啟 Web 後依原 Id 讀回。 |
| AC-12 輸入驗證、AC-13 查無資料、AC-14 系統時間 | M3 的邊界與固定 UTC 時間測試、M4 的 UTC+8 畫面，以及 M5 的表單回顯與 GET／POST 404 紀錄。 |
| AC-15 CSRF、AC-16 XSS、AC-17 Overposting | M5 記錄三種表單拒絕缺少或無效 Token、各頁 HTML 編碼及夾帶 Id／時間欄位的結果。 |
| AC-18 敏感資訊 | 本節的追蹤檔檢查，以及以環境變數啟動 Web、以 User Secrets 執行整合測試的結果。 |
| AC-19 依賴方向、AC-20 Generic Repository、AC-21 Generic Service | M5 核對專案參考及 Controller 呼叫，M3 驗證共用 scope 與提交時機、五種服務流程及映射。 |
| AC-22 型別分離、AC-23 EF Core 隔離 | M3、M5 核對 Entity、DTO、頁面模型與手動映射，M3 核對 Domain、Application 的套件及契約。 |
| AC-24 單元測試、AC-25 整合測試 | 本節的 42 個單元與 5 個 SQL Server 整合測試全數通過。個別測試名稱與行為見 M3、M5。 |
