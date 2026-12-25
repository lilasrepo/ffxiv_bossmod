# Boss Mod（繁中服移植版）

顯示首領戰的機制提示與安全位置，並提供自動循環與自動走位。AutoDuty 等自動化插件會用它來處理戰鬥。

這是 [awgil/ffxiv_bossmod](https://github.com/awgil/ffxiv_bossmod) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 機制雷達：畫出攻擊範圍與安全位置
- 自動循環：依預設（preset）自動施放技能
- AI 模式：自動走位、跟隨隊員
- 重播：記錄並回放戰鬥過程

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **Boss Mod** 並安裝。

## 使用方式

輸入 `/vbm` 開啟設定。要用自動循環時，輸入 `/vbm ar` 開啟循環視窗並選擇預設。

| 指令 | 說明 |
|---|---|
| `/vbm` | 開啟設定 |
| `/vbm ar` | 開關自動循環視窗 |
| `/vbm ar set <預設名稱>` | 改用指定的預設 |
| `/vbm ar clear` | 清除目前的預設 |
| `/vbm ai on` | 開啟 AI 模式 |
| `/vbm ai off` | 關閉 AI 模式 |
| `/vbm r` | 開關重播管理視窗 |

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：veyn
- 原始 repo：[awgil/ffxiv_bossmod](https://github.com/awgil/ffxiv_bossmod)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [awgil/ffxiv_bossmod](https://github.com/awgil/ffxiv_bossmod) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
