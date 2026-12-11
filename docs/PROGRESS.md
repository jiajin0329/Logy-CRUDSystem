# Phase 1 實作進度

## 目前進度與下一步

| 交接項目 | 目前紀錄 |
| --- | --- |
| 目前里程碑 | M1 專案可建置已完成，下一個里程碑為 M2 資料庫結構。 |
| 上次完成 | 建立 `.sln` 和六個專案，搬移 MVC 範本，設定共用編譯與 NuGet 集中版本管理。AC-01、AC-02 已通過。 |
| 尚待驗收 | AC-19 的專案參考方向已確認。待 M5 驗證 `TodoController` 透過應用服務操作後，再勾選整項。 |
| 下一步 | 在 Domain 建立 `BaseEntity`、`TodoItem` 與 `TodoStatus`，接著在 Infrastructure 加入 `AppDbContext` 與 SQL Server 映射，準備初始 Migration。 |

各里程碑的交付內容見 [SPEC.md 第 3 節](specs/SPEC.md#3-實作順序與交付物)，正式驗收結果見[第 4 節](specs/SPEC.md#4-第一階段驗收清單)。

## 各里程碑紀錄

| 里程碑 | 狀態 | 已驗證的工作與結果 |
| --- | --- | --- |
| M1 專案可建置 | 已完成 | `dotnet --version` 回傳 `10.0.403`，`dotnet sln Logy-CRUDSystem.sln list` 列出四個正式專案與兩個測試專案。`dotnet restore Logy-CRUDSystem.sln` 還原全部六個專案（AC-01），`dotnet build Logy-CRUDSystem.sln --no-restore` 成功，0 個警告、0 個錯誤（AC-02）。逐一用 `dotnet msbuild -getProperty:TargetFramework,Nullable,ImplicitUsings,TreatWarningsAsErrors,ManagePackageVersionsCentrally -getItem:ProjectReference` 核對六個專案的共用設定與四個正式專案的直接參考方向（AC-19 部分）。搬移的 MVC 範本產生 `Logy.CRUDSystem.Web.styles.css`，既有預設路由為 `Home/Index`。 |
| M2 資料庫結構 | 待實作 | — |
| M3 後端 CRUD | 待實作 | — |
| M4 網頁畫面 | 待實作 | — |
| M5 網頁互動 | 待實作 | — |
| M6 整體交付 | 待實作 | — |

M1 執行 `dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build`，VSTest 載入測試組件，回報目前沒有測試案例。單元與 SQL Server 整合測試的驗收依後續里程碑執行。
