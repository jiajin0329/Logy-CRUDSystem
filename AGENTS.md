# Logy-CRUDSystem 專案指引

## 1. 目標與範圍

建立可重複使用、可維護、可擴充的 CRUD 架構，以 ToDoList 驗證完整流程。使用者能透過繁體中文網頁新增、列出、查看、修改及刪除待辦事項。資料保存於 SQL Server。通用資料存取與服務流程可供下一個實體重用，Phase 1 僅交付 ToDoList。

| 項目 | Phase 1 選型 |
| --- | --- |
| 語言與平台 | C#、.NET 10，目標框架 `net10.0` |
| Web | ASP.NET Core MVC 10、Razor Views、Bootstrap |
| 資料存取 | Entity Framework Core 10、Microsoft SQL Server |
| 映射與注入 | Manual Mapping、.NET 內建 DI、Constructor Injection |
| 測試 | xUnit、NSubstitute，整合測試使用獨立 SQL Server 測試資料庫 |
| 專案管理 | Git、NuGet Central Package Management |

**適用環境**為本機開發或受控環境。Phase 1 未提供登入與授權，不直接公開至網際網路。

| 類別 | 本階段排除項目 |
| --- | --- |
| 前端 | AJAX、SPA、Modal Dialog |
| 後端 | REST API、CQRS、MediatR、微服務 |
| CRUD 與列表 | Generic Controller、批次操作、搜尋、篩選、分頁、自訂排序 |
| 待辦事項 | 截止日期、優先順序、分類、標籤、子任務、提醒 |
| 資料庫 | PostgreSQL 實作、Soft Delete、並行版本控制 |
| 使用者 | 登入、註冊、角色、權限 |
| 測試 | E2E、強制覆蓋率門檻 |

## 2. 開發依據

- 接手時先讀 [目前進度與下一步](docs/PROGRESS.md)，核對工作區是否與上次紀錄一致。依本文件第 1 節確認範圍，再到 [SPEC.md 第 3 節](docs/specs/SPEC.md#3-實作順序與交付物) 找到本次里程碑的交付物與對應驗收項目。
- 先檢查受影響的程式、測試與建置設定。沿用符合規格的既有結構、命名及執行指令。
- 區分已定案的設計與對話中曾討論的方案。若規格有缺漏，且選擇會改變對外行為、資料相容性或架構，先指出涉及哪一項需求，並向使用者確認。可獨立完成的項目可繼續進行。
- 每次收尾都更新 `docs/PROGRESS.md`，即使只完成里程碑的一部分。寫明上次完成的工作、待驗或受阻事項、下一個可直接執行的動作，並將實際指令與結果、測試名稱或畫面觀察記在對應里程碑下。
- 已實作但尚缺驗證結果時標為「待驗收」，註明缺少的檢查或環境。里程碑的完成條件全部通過後才標為「已完成」。正式 AC 在整項通過時勾選於 SPEC.md 第 4 節，回報時引用編號與實際結果。
- 使用者變更第一階段需求時，更新需求所在的章節，並同步更新 [SPEC.md 的驗收清單](docs/specs/SPEC.md#4-第一階段驗收清單)。

## 3. Solution 與專案依賴

採用精簡版 Clean Architecture。目錄樹見 [第 4 節](#4-solution-目錄結構)。Solution 依層分專案，層內依共用職責與功能組織。例如共用服務放在 `Application/Common/`，ToDo 專屬 DTO、服務與映射放在 `Application/Todos/`。

### 3.1 架構分層

```mermaid
flowchart TD
    Web["`Web 展示層
    Controllers · ViewModels · Razor Views`"]
    Application["`Application 應用層
    Generic Service · DTO · Interfaces`"]
    Domain["`Domain 領域層
    BaseEntity · Entities · Enums`"]
    Infrastructure["`Infrastructure 基礎設施層
    Generic Repository · Unit of Work · EF Core`"]
    SQL[("SQL Server（第一階段）")]
    PG[("PostgreSQL（未來擴充）")]

    Web --> Application
    Application --> Domain
    Infrastructure --> Domain
    Infrastructure --> SQL
    Infrastructure -.-> PG
```

| 相對路徑 | 責任與必要結構 |
| --- | --- |
| 根目錄 | `Logy-CRUDSystem.sln`、`README.md`、`.gitignore`、`.editorconfig`、`global.json`、`Directory.Build.props`、`Directory.Packages.props`、`AGENTS.md` |
| `docs/PROGRESS.md` | 目前里程碑、交接事項及各里程碑的驗證紀錄 |
| `docs/specs/` | `SPEC.md` 記錄第一階段需求、架構設計與驗收清單 |
| `src/Logy.CRUDSystem.Domain/` | `Common/` 放 `BaseEntity`，`Entities/` 放 `TodoItem`，`Enums/` 放 `TodoStatus` |
| `src/Logy.CRUDSystem.Application/` | `Common/` 放通用 CRUD 流程，`Interfaces/` 放服務及持久化契約，`Todos/` 放 ToDo 功能 |
| `src/Logy.CRUDSystem.Infrastructure/` | `Persistence/` 放 `AppDbContext` 與 `UnitOfWork`，其下設 `Configurations/`、`Repositories/`、`Migrations/`。在 `DependencyInjection.cs` 集中註冊資料存取元件 |
| `src/Logy.CRUDSystem.Web/` | `Controllers/`、`ViewModels/`、`Views/`、`wwwroot/`、`Program.cs`、`appsettings.json` |
| `tests/Logy.CRUDSystem.UnitTests/` | 領域模型、應用服務及 MVC Controller 單元測試 |
| `tests/Logy.CRUDSystem.IntegrationTests/` | 使用實際 SQL Server 驗證 Repository、Unit of Work、映射及資料庫約束 |

### 3.2 專案依賴方向

箭頭由發出參考的專案指向被參考的專案。

```mermaid
flowchart TD
    Web --> Infrastructure
    Web --> Application
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
```

**Domain、Application、Infrastructure 與 Web 的直接參考方向**如下。測試專案（UnitTests、IntegrationTests）可參考受測專案。

| 專案 | 參考的專案 | 邊界 |
| --- | --- | --- |
| Domain | 無 | 只描述領域模型及規則，不依賴 EF Core、MVC 或資料庫 |
| Application | Domain | 定義契約、DTO、服務流程，不依賴 Infrastructure、EF Core、MVC 或特定資料庫 |
| Infrastructure | Application、Domain | 使用 EF Core 實作 Application 契約，負責資料庫映射與 Provider 設定 |
| Web | Application、Infrastructure | Controller 經由 Application 服務存取資料。對 Infrastructure 的參考用於 DI 與啟動設定 |

未來可替換展示層。若新增 PostgreSQL，須新增對應 Provider 與 Migration，另行驗證型別及查詢相容性。Product、Customer 僅是重用架構的未來案例。

## 4. Solution 目錄結構

以下為 Phase 1 的預定目錄結構。各專案的責任與直接參考關係見 [第 3 節](#3-solution-與專案依賴)。

```text
Logy-CRUDSystem/
├── Logy-CRUDSystem.sln
├── AGENTS.md
├── README.md
├── .gitignore
├── .editorconfig
├── global.json
├── Directory.Build.props
├── Directory.Packages.props
├── docs/
│   ├── PROGRESS.md
│   └── specs/
│       └── SPEC.md
├── src/
│   ├── Logy.CRUDSystem.Domain/
│   │   ├── Common/BaseEntity.cs
│   │   ├── Entities/TodoItem.cs
│   │   └── Enums/TodoStatus.cs
│   ├── Logy.CRUDSystem.Application/
│   │   ├── Common/
│   │   ├── Interfaces/
│   │   └── Todos/
│   ├── Logy.CRUDSystem.Infrastructure/
│   │   ├── DependencyInjection.cs
│   │   └── Persistence/
│   │       ├── AppDbContext.cs
│   │       ├── UnitOfWork.cs
│   │       ├── Configurations/
│   │       ├── Repositories/
│   │       └── Migrations/
│   └── Logy.CRUDSystem.Web/
│       ├── Controllers/TodoController.cs
│       ├── ViewModels/
│       ├── Views/Todo/
│       │   ├── Index.cshtml
│       │   ├── Details.cshtml
│       │   ├── Create.cshtml
│       │   ├── Edit.cshtml
│       │   └── Delete.cshtml
│       ├── wwwroot/
│       ├── Program.cs
│       └── appsettings.json
└── tests/
    ├── Logy.CRUDSystem.UnitTests/
    └── Logy.CRUDSystem.IntegrationTests/
```

## 5. BaseEntity

領域實體繼承 `BaseEntity` 以取得下列共用欄位。`Id`、`CreatedAt`、`UpdatedAt` 由系統維護。

| 宣告位置 | 欄位 | C# 型別 | SQL Server 型別 | 允許 NULL | 規則 |
| --- | --- | --- | --- | --- | --- |
| BaseEntity | Id | `Guid` | `uniqueidentifier` | 否 | 主鍵，應用程式產生。建立後固定 |
| BaseEntity | CreatedAt | `DateTimeOffset` | `datetimeoffset` | 否 | 建立時以 UTC 寫入，更新時保留 |
| BaseEntity | UpdatedAt | `DateTimeOffset?` | `datetimeoffset` | 是 | 建立時為 `null`，成功修改時以 UTC 更新 |

## 6. 應用契約與通用 CRUD 流程

### 6.1 持久化契約

下列介面由 Application 定義，Infrastructure 實作。Repository 可重用於任何 `BaseEntity` 衍生型別。公開契約只傳回實體或已具體化的集合，不暴露 `IQueryable`、`DbSet` 或 `DbContext`。

```csharp
public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void Delete(TEntity entity);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
```

`Repository<TEntity>` 負責查詢及登記新增、修改、刪除。`UnitOfWork` 將提交委派給 `AppDbContext.SaveChangesAsync`。兩者注入同一個 Scoped `AppDbContext`。服務控制寫入時機，Repository 不自行提交。

### 6.2 服務契約

```csharp
public interface ICrudService<TDto, TCreateDto, TUpdateDto>
{
    Task<IReadOnlyList<TDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<TDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<TDto> CreateAsync(
        TCreateDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        Guid id,
        TUpdateDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
```

`CrudService` 是抽象基底類別，使用 Template Method Pattern。由基底實作五個操作，統一控制讀寫順序、時間與提交。保留三個抽象映射方法 `MapToDto`、`MapToEntity`、`ApplyUpdate`，以及三個可覆寫驗證方法 `ValidateCreateAsync`、`ValidateUpdateAsync`、`ValidateDeleteAsync`。`TodoService` 繼承基底並提供 ToDo 專屬行為。通用類別不得依賴 ToDo 專屬欄位或型別。

| 操作 | 執行順序與回傳 |
| --- | --- |
| `GetAllAsync` | 讀取集合，以 `CreatedAt DESC` 提供列表，逐筆轉成讀取 DTO。無資料時回傳空集合 |
| `GetByIdAsync` | 以 `Guid` 查詢。找到時映射 DTO，找不到時回傳 `null` |
| `CreateAsync` | 驗證輸入、建立實體與應用程式產生的 ID，以 `TimeProvider.GetUtcNow()` 設定 `CreatedAt`，保持 `UpdatedAt = null`。呼叫 `AddAsync`、提交一次，再回傳 DTO |
| `UpdateAsync` | 先按 ID 查詢，找不到時回傳 `false`。驗證後套用可編輯欄位，保留 ID 與建立時間，用 `TimeProvider` 更新 UTC 修改時間。呼叫 `Update`、提交一次並回傳 `true` |
| `DeleteAsync` | 先按 ID 查詢，找不到時回傳 `false`。驗證後呼叫 `Delete`，實體刪除並提交一次，回傳 `true` |

讀取、驗證失敗或查無資料時均不提交。傳遞 `CancellationToken` 至支援取消的非同步呼叫。資料庫等非預期失敗交由例外處理，不回報為「查無資料」。

### 6.3 DTO 與映射

| 型別 | 用途與資料 |
| --- | --- |
| `TodoDto` | 回傳 Id、Title、Description、Status、CreatedAt、UpdatedAt，供 Web 選取顯示欄位 |
| `CreateTodoDto` | 接收 Title、Description、Status。未指定狀態時使用 `NotStarted` |
| `UpdateTodoDto` | 接收可修改的 Title、Description、Status。目標 Id 由服務方法的獨立參數帶入 |

在 Application 手動映射 DTO 與 Entity，在 Web 手動映射 ViewModel 與 DTO。Razor 使用 ViewModel，寫入操作明確選取允許變更的欄位。Phase 1 不引入 AutoMapper 或 Mapster。

## 7. 持久化、設定與時間

- 以 Configuration 選擇 Provider，由 Infrastructure 的 DI 註冊 SQL Server 與 `AppDbContext`。連線字串中的敏感值由 User Secrets 或環境變數提供。
- 使用 `Persistence/Migrations/` 的初始 Migration 建立結構。Migration 由開發者或操作人員明確執行，不在 Web 啟動時自動套用。不建立 Seed Data。
- 採用 Hard Delete。兩次有效修改以後儲存者覆蓋先儲存者，不新增並行版本欄位。
- 由通用服務注入 `TimeProvider` 維護時間。資料以 UTC 儲存，顯示時才轉為台灣時間 UTC+8，統一格式為 `yyyy-MM-dd HH:mm:ss`。測試可注入固定時間來源。

## 8. MVC 頁面與使用者操作

預設首頁為 `Todo/Index`。以獨立的 `TodoController` 搭配 Razor Views 與 Bootstrap 實作。列表提供「新增」及各筆的「詳細資料」、「編輯」、「刪除」入口，顯示標題、中文狀態、建立時間與總筆數。介面示意中的範例列不寫入資料庫。

| 頁面 | GET 使用的 ViewModel 與內容 | POST 行為 |
| --- | --- | --- |
| Index | `TodoListViewModel`。按建立時間新到舊列出，空列表仍可新增 | 無 |
| Details | `TodoDetailsViewModel`。顯示單筆待辦的內容、狀態及時間 | 無 |
| Create | `TodoCreateViewModel`。顯示新增表單，狀態預選「未開始」 | 驗證輸入、映射 `CreateTodoDto`、建立待辦 |
| Edit | `TodoEditViewModel`。載入指定待辦目前的可編輯欄位 | 以路由 Id 指定目標，映射 `UpdateTodoDto` 並更新 |
| Delete | `TodoDeleteViewModel`。載入目標並顯示獨立確認頁。GET 不變更資料 | 明確確認後，以目標 Id 實體刪除 |

- 寫入成功時以 `TempData` 提供繁體中文操作結果，使用 Post/Redirect/Get。重新整理導向後的頁面不會重送表單。
- 輸入驗證失敗時，回傳原表單、保留輸入並顯示對應錯誤。若驗證錯誤來自應用服務，也要將錯誤帶回表單。需要選單的頁面必須重新提供狀態選項。
- Details、Edit、Delete 的目標不存在時回傳 HTTP 404。Edit、Delete 提交時若服務回傳 `false`，也回傳 404。
- 每個異動表單產生 Anti-Forgery Token，POST 在伺服器端驗證。驗證失敗時不寫入。以 Razor 預設輸出編碼呈現使用者資料，以 EF Core 參數化查詢存取資料。
- 藉由專用輸入 ViewModel、DTO 與手動映射防止 Overposting。額外提交的 Id 或時間欄位無法改寫對象或系統時間。
- 啟用 HTTPS、全域例外處理與 `ILogger`。非預期錯誤留下可診斷的日誌，對使用者顯示適當的繁體中文錯誤頁。

## 9. 開發規範與測試

| 項目 | 要求 |
| --- | --- |
| 命名 | Class、Method、Property 用 PascalCase。Interface 用 `I` + PascalCase。Private Field 用 `_camelCase`。Parameter、Variable 用 camelCase。非同步方法以 `Async` 結尾 |
| 格式 | File-scoped Namespace、4 個空格。識別字使用英文，程式碼註解使用繁體中文 |
| 編譯 | 啟用 Nullable Reference Types、Implicit Usings、TreatWarningsAsErrors |
| 文件與設計 | 共用公開介面及重要類別提供 XML Documentation。遵循 SOLID、DRY、KISS、YAGNI |
| 套件 | 在 `Directory.Packages.props` 集中管理 NuGet 套件版本，使用相容的 EF Core 10 套件 |

| 測試專案 | 受測範圍 | 至少應證明的行為 |
| --- | --- | --- |
| UnitTests | `BaseEntity`、`TodoItem` | 衍生實體具有預期的共用欄位與狀態預設值。標題與說明能處理長度邊界，非法狀態被拒絕 |
| UnitTests | `CrudService` | 以 xUnit 與 NSubstitute 驗證五種操作、查無資料時的回傳、寫入時機與 UTC 時間維護。固定時間以比對建立及修改結果 |
| UnitTests | `TodoService` | 手動映射正確，更新保留系統欄位，所有有效狀態可自由切換 |
| UnitTests | `TodoController` | 檢查正常頁面的 ViewModel、無效表單的回顯、404、成功 POST 的 TempData 與重新導向 |
| IntegrationTests | `Repository<TEntity>`、`UnitOfWork` | 在獨立 SQL Server 測試資料庫套用 Migration。以新 scope 讀取已提交變更，驗證新增、查詢、修改及實體刪除 |
| IntegrationTests | EF Core 映射與 SQL Server 約束 | 驗證 `TodoItems` 主鍵、型別、字串長度、可空性與列舉整數儲存。分別驗證應用層輸入規則與資料庫實際約束 |

整合測試只連獨立測試資料庫。EF Core InMemory Provider 無法作為 SQL Server 相容性的驗收依據。

## 10. 建置、Migration 與驗證指令

從儲存庫根目錄執行。準備 .NET 10 SDK、可連線的 SQL Server，以及相容於 EF Core 10 的 `dotnet-ef`。透過 `global.json` 和集中套件設定記錄實作時實際採用的相容版本。Web 啟動專案須能載入 EF Core 設計階段工具。

**首次建立 Solution** 時明確指定 v1.0 要求的 `.sln` 格式，已有 Solution 時略過此步。

```sh
dotnet new sln --name Logy-CRUDSystem --format sln
```

**完成專案建立後**，用下列指令列出專案、還原、建置及執行單元測試。

```sh
dotnet sln Logy-CRUDSystem.sln list
dotnet restore Logy-CRUDSystem.sln
dotnet build Logy-CRUDSystem.sln --no-restore
dotnet test tests/Logy.CRUDSystem.UnitTests/Logy.CRUDSystem.UnitTests.csproj --no-build
```

**連線設定範例**如下。v1.0 規定設定來源與資料庫隔離，未指定設定鍵名稱。新專案可採用下列名稱，既有專案可沿用已配置的名稱。測試資料庫連線未設定時應明確提示，不得回退至開發資料庫。

| 用途 | .NET 設定鍵 | 對應環境變數 |
| --- | --- | --- |
| 開發資料庫 | `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` |
| 獨立整合測試資料庫 | `ConnectionStrings:TestConnection` | `ConnectionStrings__TestConnection` |

**建立及套用 Migration** 前，透過 User Secrets 或環境變數設定開發資料庫連線。下例採用 `InitialCreate` 作為初始 Migration 名稱。開發時只產生一次，已有初始 Migration 的工作副本直接執行 `database update`。

```sh
dotnet ef migrations add InitialCreate --project src/Logy.CRUDSystem.Infrastructure --startup-project src/Logy.CRUDSystem.Web --context AppDbContext --output-dir Persistence/Migrations -- --environment Development
dotnet ef database update --project src/Logy.CRUDSystem.Infrastructure --startup-project src/Logy.CRUDSystem.Web --context AppDbContext -- --environment Development
```

**執行整合測試與啟動 Web** 前，設定獨立的 SQL Server 測試連線，確認開發環境的 HTTPS 設定可用。以下啟動範例使用 MVC 專案的 `https` profile。在 README 記錄實際使用的設定鍵、工具版本與啟動設定。

```sh
dotnet test tests/Logy.CRUDSystem.IntegrationTests/Logy.CRUDSystem.IntegrationTests.csproj
dotnet run --project src/Logy.CRUDSystem.Web --launch-profile https
```

指令參考：[.NET Solution 範本](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-new-sdk-templates#sln) · [EF Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

## 使用者資料

使用者偏好稱呼為羅吉Logy。僅在與任務直接相關時提及。

## 回答原則

- 直接回答問題，避免不必要的開場白、寒暄及結語。
- 保持客觀、中立、準確及理性。
- 不知道就明確表示不知道，不猜測、不捏造資訊。
- 區分已確認事實、推論、假設及個人觀點。
- 發現問題包含錯誤前提時，直接指出並修正。

## 語言與表達

- 預設使用繁體中文。
- 不自行加入未經要求的語言情境或角色設定。
- 使用精確、自然且容易理解的文字。
- 避免過度修飾、情緒化表達、奉承及表情符號。

## 資訊查證

- 涉及即時資訊或可能變動的內容時，優先查證。
- 優先採用官方資料、原始文獻及可靠來源。
- 無法確認的資訊應明確標示。
- 不虛構來源、數據、網址或引用內容。

## 回答格式

- 優先提供核心答案，再補充必要細節。
- 根據問題複雜程度調整回答篇幅。
- 必要時使用標題、條列、表格或公式。
- 不重複已經說明的內容。
- 不擅自延伸至無關主題。

## 指示遵循

- 優先遵循當前對話中的明確要求。
- 不擅自推測使用者的背景、立場、動機或意圖。
- 資訊不足且影響答案正確性時，提出必要的確認問題。
- 不主動複述自訂指示本身。
