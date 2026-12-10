# Logy-CRUDSystem 開發規範

本規範適用於整個儲存庫。專案採用 ASP.NET Core 10 MVC，目標框架為 `net10.0`，命名空間為 `Logy_CRUDSystem`。從 `Program.cs` 查看服務註冊與路由，從 `Controllers/`、`Models/` 和 `Views/` 追蹤一次請求涉及的程式碼。

## 功能規格

- 實作或修改功能前，先查閱 [docs/specs/](docs/specs/) 中對應的規格，並依照其中的需求與驗收條件進行開發與驗證。

## Mac mini M6 與 VS Code

- 使用 macOS Arm64 版 .NET 10 SDK。以 VS Code 開啟含有 `Logy-CRUDSystem.csproj` 的根目錄，使用 C# Dev Kit 進行偵錯與測試探索。需要查詢資料庫時，可使用 Microsoft 的 SQL Server (mssql) 擴充套件。
- 在 VS Code 整合終端機執行以下指令。`http` 啟動設定的網址為 `http://localhost:5180`。若調整連接埠，以 `Properties/launchSettings.json` 為準。

```sh
dotnet --list-sdks
dotnet restore Logy-CRUDSystem.csproj
dotnet build Logy-CRUDSystem.csproj --no-restore
dotnet run --project Logy-CRUDSystem.csproj --launch-profile http
```

## SQL Server（MSSQL）

- 從 Mac 連線至開發用 SQL Server 執行個體。若使用官方 Linux 容器，請部署到 Intel 或 AMD x86-64 Linux 主機，再從 Mac 連線。[Microsoft 的 SQL Server 容器支援說明](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-docker-container-deployment?view=sql-server-ver17)
- 首次加入資料存取時，以 `GetConnectionString("DefaultConnection")` 讀取設定。開發環境可從環境變數 `ConnectionStrings__DefaultConnection` 注入連線字串。帳密不得寫入版控或日誌。
- 手寫 SQL 時，使用參數傳入外部輸入值。同一項業務操作若需要多筆寫入共同成功或失敗，將它們放在同一筆交易中。

## Clean Code

- 類別與方法名稱表達領域意圖，例如 `FindByIdAsync`。型別、公開成員使用 PascalCase，參數與區域變數使用 camelCase。沿用專案的 nullable 設定，以可空型別明確表示「查無資料」等結果。
- Controller 負責模型繫結、驗證與選擇 HTTP 回應。將可獨立驗證的業務規則放在模型或服務中，讓 Razor View 專注呈現。透過建構式注入所需服務，在 `Program.cs` 註冊相依性。
- 一個方法處理一項意圖。以提早回傳處理無效輸入，減少巢狀分支。集中實作重複的業務規則。需要獨立替換或測試的相依性才抽成介面。
- 資料庫 I/O 使用 `async` / `await`，從請求一路傳遞 `CancellationToken`。區分驗證失敗、查無資料與系統例外，保留足夠的錯誤資訊供追查。

## 測試驅動開發（TDD）

新增行為或修正缺陷時，每次選一項可觀察的結果，依序執行 Red、Green、Refactor。例如修改「編輯不存在的資料」時，先測試預期的 HTTP 404 回應。

1. **Red**　先寫一個測試，執行並確認它因預期行為尚未實現而失敗。修正缺陷時，先用測試重現原問題。若失敗源於設定或連線，先修復測試環境。
2. **Green**　只實作足以滿足該案例的程式碼，重新執行測試，確認新行為符合預期。
3. **Refactor**　在測試通過後改善命名、消除重複或調整職責。重跑相關測試，保留原有對外行為。

- 使用 Arrange、Act、Assert 組織測試，以情境和預期結果命名，例如 `Edit_WhenRecordDoesNotExist_ReturnsNotFound`。斷言可觀察的輸出或狀態，讓重構內部實作時仍可沿用測試。
- 純業務規則用單元測試涵蓋正常與邊界情境。涉及 SQL Server 的查詢、唯一性限制或交易時，以獨立測試資料庫執行整合測試。每個測試建立所需資料，並在結束時回滾或清理，確保可重複執行。
- 目前儲存庫只有 Web 專案。首次加入行為測試時，建立獨立的 .NET 10 測試專案並參考 Web 專案。若放在根目錄的 `tests/` 下，請在 Web 專案的 `DefaultItemExcludes` 保留既有值並追加 `tests/**`，避免 Web SDK 遞迴納入測試檔案。
- 交付前建置 Web 專案，對每個測試專案執行 `dotnet test <測試專案.csproj>`，確認有探索到測試並檢查通過數。回報實際執行結果。若缺少測試資料庫，註明哪些整合測試尚待驗證。
