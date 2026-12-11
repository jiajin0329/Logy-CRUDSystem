# Logy-CRUDSystem

## 專案目的與現況

本專案以繁體中文待辦清單（ToDoList）驗證可重用的 CRUD 架構。Phase 1 的目標是讓使用者透過網頁新增、列出、查看、修改及刪除待辦事項，並將資料儲存在 SQL Server。

目前的程式是 ASP.NET Core MVC 範本，目標框架為 `net10.0`，預設首頁為 `Home/Index`。待辦功能與 SQL Server 資料存取仍待實作。

## 本機啟動

安裝 .NET 10 SDK 後，在儲存庫根目錄執行下列指令啟動 MVC 範本。

```sh
dotnet run --project Logy-CRUDSystem.csproj --launch-profile https
```

啟動後，開啟 [https://localhost:7235](https://localhost:7235) 即可查看首頁。

## 專案文件

- [Phase 1 需求與驗收清單](docs/specs/SPEC.md)
- [架構與開發指引](AGENTS.md)
