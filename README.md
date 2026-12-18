# Logy-CRUDSystem

以 ASP.NET Core MVC、EF Core 與 SQL Server 實作繁體中文待辦清單。從首頁可新增、查看、編輯與刪除待辦事項。Phase 1 適用於本機或受控環境，尚未提供登入與授權。

## 1. 準備開發環境

從儲存庫根目錄執行以下指令。安裝 .NET 10 SDK `10.0.403` 或 `10.0.4xx` 中較新的穩定修補版本。專案使用 EF Core `10.0.15`，首次安裝對應的 CLI 可執行：

```sh
dotnet tool install --global dotnet-ef --version 10.0.15
```

若已有全域工具，可用 `dotnet ef --version` 核對版本。macOS 或 Linux 的全域工具目錄為 `$HOME/.dotnet/tools`，需加入 `PATH`。從根目錄確認 SDK、工具與六個專案後，還原集中管理的 NuGet 套件並建置：

```sh
dotnet --version
dotnet ef --version
dotnet sln Logy-CRUDSystem.sln list
dotnet restore Logy-CRUDSystem.sln -m:1
dotnet build Logy-CRUDSystem.sln --no-restore -m:1 -p:UseSharedCompilation=false
```

## 2. 設定 SQL Server 連線

準備可連線的 SQL Server，為 Web 開發和整合測試各指定一個資料庫。首次驗證請使用空白資料庫。帳號需要能套用 Migration 及讀寫資料。資料庫若尚未建立，執行 Migration 的帳號還需有建立資料庫的權限。`Database:Provider` 已設為 `SqlServer`。

| 用途 | User Secrets 所屬專案 | 設定鍵 | 可覆寫的環境變數 |
| --- | --- | --- | --- |
| Web 與 EF CLI | Web | `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` |
| SQL Server 整合測試 | IntegrationTests | `ConnectionStrings:TestConnection` | `ConnectionStrings__TestConnection` |

將下列佔位文字換成各自的完整 SQL Server 連線字串，包含伺服器、目標資料庫及該環境所需的驗證資訊。也可在啟動程序前設定上表的環境變數。請將實際的資料庫認證資訊保留在版本控制之外。

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<開發資料庫連線字串>" --project src/Logy.CRUDSystem.Web
dotnet user-secrets set "ConnectionStrings:TestConnection" "<測試資料庫連線字串>" --project tests/Logy.CRUDSystem.IntegrationTests
```

本專案目前指定本機 `Logy.CRUDSystem` 作為測試庫。在新環境可依用途命名，例如 Web 使用 `LogyCrud_Dev`，測試使用 `LogyCrud_Test`。整合測試缺少測試連線或未指定目標資料庫時會回報設定錯誤。

## 3. 套用 Migration 並啟動網站

從儲存庫手動套用既有的 `20261211174116_InitialCreate`。指定 Development 讓 Web 啟動專案讀取開發用 User Secrets。

```sh
dotnet ef database update --no-build --project src/Logy.CRUDSystem.Infrastructure --startup-project src/Logy.CRUDSystem.Web --context AppDbContext -- --environment Development
```

首次套用後會建立空的 `dbo.TodoItems` 資料表。確認本機信任 ASP.NET Core HTTPS 開發憑證，再使用 Development 環境的 `https` profile 啟動：

```sh
dotnet dev-certs https --check --trust
# 若尚無受信任的開發憑證，先執行 dotnet dev-certs https --trust
dotnet run --no-build --project src/Logy.CRUDSystem.Web --launch-profile https
```

開啟 [本機待辦清單](https://localhost:7235/)。根路徑對應 `Todo/Index`，首次開啟空庫會顯示「待辦事項」、「共 0 筆」與「新增」。若預設連接埠已占用，按 Ctrl+C 結束本次啟動後，可改用下列指令並開啟 [替代連接埠的首頁](https://localhost:17246/)。

```sh
dotnet run --no-build --project src/Logy.CRUDSystem.Web --launch-profile https -- --urls https://localhost:17246
```

## 4. 執行測試

完成建置後，分別執行兩個測試專案。單元測試可單獨執行，涵蓋 Domain、通用 CRUD 流程、ToDo 映射與 MVC Controller。

```sh
dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build
dotnet test tests/Logy.CRUDSystem.IntegrationTests/Logy.CRUDSystem.IntegrationTests.csproj --no-build
```

整合測試讀取第 2 步指定的測試庫，自動套用 Migration，以新 scope 驗證提交前後的 CRUD 結果，並查核 SQL Server 的欄位、主鍵及約束。CRUD 案例依自己的 Id 清除測試資料，約束案例在交易內執行並回滾。

完整驗收結果見[里程碑紀錄](docs/PROGRESS.md)，各項條件見[Phase 1 驗收清單](docs/specs/SPEC.md#4-第一階段驗收清單)。專案分層與開發規範見[開發指引](AGENTS.md)。
