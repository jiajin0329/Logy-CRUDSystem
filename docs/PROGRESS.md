# Phase 1 實作進度

## 目前進度與下一步

| 交接項目 | 目前紀錄 |
| --- | --- |
| 目前里程碑 | M2 資料庫結構已完成。下一個里程碑為 M3 後端 CRUD。 |
| 上次完成 | 透過 Web User Secrets 連上空白開發資料庫並手動套用 `InitialCreate`。已查驗實際欄位、主鍵及初始筆數，AC-03 通過。 |
| 尚待驗收 | AC-18 已驗證開發連線，待 M6 完成整體設定及獨立測試連線檢查。AC-19 待 M5 核對 Controller。 |
| 下一步 | 依 SPEC 第 3 節 M3 實作待辦領域驗證與邊界測試，再建立 Application 的持久化與 CRUD 服務契約。 |

各里程碑的交付內容見 [SPEC.md 第 3 節](specs/SPEC.md#3-實作順序與交付物)，正式驗收結果見[第 4 節](specs/SPEC.md#4-第一階段驗收清單)。

## 各里程碑紀錄

| 里程碑 | 狀態 | 已驗證的工作與結果 |
| --- | --- | --- |
| M1 專案可建置 | 已完成 | `dotnet --version` 回傳 `10.0.403`，`dotnet sln Logy-CRUDSystem.sln list` 列出四個正式專案與兩個測試專案。`dotnet restore Logy-CRUDSystem.sln` 還原全部六個專案（AC-01），`dotnet build Logy-CRUDSystem.sln --no-restore` 成功，0 個警告、0 個錯誤（AC-02）。逐一用 `dotnet msbuild -getProperty:TargetFramework,Nullable,ImplicitUsings,TreatWarningsAsErrors,ManagePackageVersionsCentrally -getItem:ProjectReference` 核對六個專案的共用設定與四個正式專案的直接參考方向（AC-19 部分）。搬移的 MVC 範本產生 `Logy.CRUDSystem.Web.styles.css`，既有預設路由為 `Home/Index`。 |
| M2 資料庫結構 | 已完成 | 在 SQL Server 開發資料庫 `Logy.CRUDSystem` 套用 `20261211174116_InitialCreate`。六個欄位、主鍵均符合規格，初始待辦為 0 筆（AC-03）。 |
| M3 後端 CRUD | 待實作 | — |
| M4 網頁畫面 | 待實作 | — |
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
