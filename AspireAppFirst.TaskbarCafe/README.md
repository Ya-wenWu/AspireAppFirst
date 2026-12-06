# AspireAppFirst.TaskbarCafe

住在 Windows 工作列上的迷你咖啡館(Avalonia + CsWin32,.NET 10)。

靈感來自 r/dotnet 上的 *Little Window Café*;本專案為獨立實作的簡化骨架,不含原作美術或程式碼。

## 架構

| 層 | 技術 | 位置 |
|---|---|---|
| UI / 渲染 | Avalonia(透明、無邊框、置頂視窗) | `MainWindow.axaml`, `Game/CafeScene.cs` |
| 遊戲邏輯 | 純 C#,與 UI 無關 | `Game/CafeState.cs` |
| Win32 整合 | CsWin32(source generator) | `Platform/TaskbarDocker.cs`, `NativeMethods.txt` |

## Win32 處理重點

- **貼齊工作列**:`FindWindow("Shell_TrayWnd")` + `GetWindowRect`,位置沒變就不更新(避免閃爍)。
- **不搶焦點、不進 Alt+Tab**:`WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE`。
- **維持置頂**:`SetWindowPos(HWND_TOPMOST, SWP_NOACTIVATE | SWP_NOMOVE | SWP_NOSIZE)`。
- **全螢幕時隱藏**:`SHQueryUserNotificationState`。

## 執行(僅 Windows)

```
dotnet run --project AspireAppFirst.TaskbarCafe
```

右鍵點視窗即可關閉。

## 與 Aspire 的關係

此專案是桌面程式,刻意**沒有**加進 `AppHost`(F5 時不會每次都彈出視窗,也避免非 Windows 環境出錯)。
需要時可在 `AppHost.cs` 加上 `builder.AddProject<Projects.AspireAppFirst_TaskbarCafe>("taskbarcafe");`
並在 AppHost csproj 加 ProjectReference。

## 待辦

- 換成像素精靈圖與動畫
- 經營面板(菜單、升級、發明飲品)
- 存檔、Steamworks.NET 整合
