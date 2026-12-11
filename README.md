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

## 本機啟動

目前 Web 專案仍提供 ASP.NET Core MVC 範本首頁 `Home/Index`。建置後可使用 `https` profile 啟動。

```sh
dotnet run --project src/Logy.CRUDSystem.Web --launch-profile https
```

啟動後，開啟 [https://localhost:7235](https://localhost:7235) 即可查看首頁。

## 專案文件

- [Phase 1 需求與驗收清單](docs/specs/SPEC.md)
- [架構與開發指引](AGENTS.md)
