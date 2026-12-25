# IntelRoute

**繁體中文** · [简体中文](README.zh-Hans.md) · [English](README.md)

用 Intel 內顯處理瀏覽器、通訊及文書工作，為本地 AI 推理保留更多 NVIDIA 顯存。

[下載 Windows x64 版](https://github.com/Herman6788/IntelRoute/releases/latest) · [MIT 授權](LICENSE)

## 使用方式

1. 將 ZIP 解壓縮至固定資料夾，開啟 **IntelRoute.exe**。程式未經數位簽署，也可自行編譯。
2. 在視窗底部選擇繁體中文、简体中文或 English。下次開啟會保留選擇。
3. 選取程式，或按「加入程式」選擇桌面執行檔。選擇「Intel 省電」、「NVIDIA 高效能」或「Windows 決定」，再重新開啟該程式。
4. 在「設定」開啟「自動分流」後，每兩分鐘檢查一次已知程式。首次使用預設關閉，也可選擇登入時啟動。

清單顯示已儲存的偏好。請在工作管理員的 GPU 引擎欄確認實際使用情況。自動分流會保留現有選擇。程式更新後若路徑改變，可能需要重新指定。

## 還原與移除

「撤銷手動」可還原單一程式。若自動分流仍開啟，原本沒有偏好的白名單程式可能再次套用省電設定。移除前請按「還原並暫停」、取消登入時啟動、從通知區結束工具，再刪除資料夾。

## 相容性與私隱

建議 Windows 10／11 x64、.NET Framework 4.8、Intel 內顯及 NVIDIA 獨顯。已在 Intel UHD 配 RTX 4090 Laptop 測試。請先確認 Windows 顯示設定的省電與高效能選項對應正確。外接螢幕仍可能佔用獨顯顯存。

設定只儲存在目前使用者的登錄檔。工具不傳送遙測資料，不改驅動或功耗。GPU Unlock、Idle Guard、Python 與 Strata 依名稱或路徑排除。可在原始碼目錄執行 PowerShell 的 **.\build.ps1** 編譯及測試。
