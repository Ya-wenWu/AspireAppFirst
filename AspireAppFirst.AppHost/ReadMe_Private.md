# 開發紀錄
 - [2026/11/9 ](https://learn.microsoft.com/en-us/agent-framework/overview/?pivots=programming-language-csharp)


## AppHost
 - AppHost 只負責「開箱、指派資源與拉線」，它本身不負責寫實際的 AI 業務邏輯。
 - AppHost 專案只需要保留 .NET Aspire 相關的 Hosting 套件即可


## ApiService
 - 將 Agent 程式碼與套件，裝在這些負責執行邏輯的後端專案
 - 把 Agent 寫成一個 Minimal API（端點）
```
dotnet add package Microsoft.Agents.AI.Foundry --prerelease
```
```
dotnet add package Azure.Identity
```