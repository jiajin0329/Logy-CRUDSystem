# Logy-CRUDSystem

## 專案目的與現況

本專案以繁體中文待辦清單（ToDoList）驗證可重用的 CRUD 架構。Phase 1 的目標是讓使用者透過網頁新增、列出、查看、修改及刪除待辦事項，並將資料儲存在 SQL Server。

[目前進度與下一步](docs/PROGRESS.md) 記錄上次完成的工作、各里程碑的驗收結果，以及下次接手的起點。

## 本機建置

安裝 `global.json` 指定的 .NET SDK `10.0.403` 或同一功能版本中較新的修補版本，再從儲存庫根目錄執行下列指令。

```sh
dotnet sln Logy-CRUDSystem.sln list
dotnet restore Logy-CRUDSystem.sln
dotnet build Logy-CRUDSystem.sln --no-restore
```

## 開發資料庫

`Database:Provider` 預設為 `SqlServer`。請為本專案指定一個空白 SQL Server 開發資料庫，將連線字串存入 Web 專案的 User Secrets，或設定環境變數 `ConnectionStrings__DefaultConnection`。User Secrets 的設定指令如下，請將佔位文字換成本機連線字串。

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<開發資料庫連線字串>" --project src/Logy.CRUDSystem.Web
```

本專案使用 EF Core 與 `dotnet-ef` 10.0.15。首次安裝 CLI 後，從儲存庫根目錄手動套用已有的初始 Migration。

```sh
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef database update --project src/Logy.CRUDSystem.Infrastructure --startup-project src/Logy.CRUDSystem.Web --context AppDbContext -- --environment Development
```

## 後端測試

從根目錄執行單元測試與 SQL Server 整合測試。整合測試使用測試專案 User Secrets 的 `ConnectionStrings:TestConnection`，也可用環境變數 `ConnectionStrings__TestConnection` 覆寫。本專案目前指定本機 `Logy.CRUDSystem` 作為測試庫。請在新環境明確指定測試資料庫。

```sh
dotnet user-secrets set "ConnectionStrings:TestConnection" "<測試資料庫連線字串>" --project tests/Logy.CRUDSystem.IntegrationTests
dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj
dotnet test tests/Logy.CRUDSystem.IntegrationTests/Logy.CRUDSystem.IntegrationTests.csproj
```

整合測試會套用尚未執行的 Migration。CRUD 案例以新產生的 Id 驗證提交與實體刪除，資料庫約束案例則在交易內執行並回滾。

## 本機啟動

目前 Web 專案仍提供 ASP.NET Core MVC 範本首頁 `Home/Index`。建置後可使用 `https` profile 啟動。

```sh
dotnet run --project src/Logy.CRUDSystem.Web --launch-profile https
```

啟動後，開啟 [https://localhost:7235](https://localhost:7235) 即可查看首頁。

## 專案文件

- [Phase 1 需求與驗收清單](docs/specs/SPEC.md)
- [架構與開發指引](AGENTS.md)
