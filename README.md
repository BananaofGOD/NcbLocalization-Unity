# NcbLocalization + NcbSave

Unity 本地化系統 + EasySave 3 統一存檔，適合 Roguelike / 獨立遊戲。  
CSV 驅動、TMPro 支援、多語言切換、自動偵測系統語言、偏好持久化。

## 功能

- **CSV 翻譯表** — 一目了然、易俾 AI/翻譯員處理、支援 `{0}` 格式化、TMPro Rich Text
- **NcbLocalizedTMP** — 掛喺 TMPro 上，填 key 即翻譯
- **系統語言偵測** — 第一次開 game 自動揀最近語言，繁體台灣/香港 → zh_TR
- **偏好持久化** — 用 Easy Save 3 存語言選擇，單檔方便 Steam Cloud
- **NeoFPS 選單整合** — `NcbOptionsMenuLanguage` 可插入 Settings 面板

## 依賴

| 套件 | 必備 |
|------|------|
| **TextMeshPro** | 是 (Unity 內建) |
| **Easy Save 3** | 是 (語言偏好儲存) |
| **NeoFPS** | 否 (只係 `NcbOptionsMenuLanguage` 需要) |

## 安裝

1. 將 `NcbLocalization` 同 `NcbSave` 兩個資料夾複製到專案嘅 `Assets/` 根目錄
2. 確保專案已安裝 **Easy Save 3** 同 **TextMeshPro**
3. 喺場景建立空 GameObject，掛上 `NcbSaveManager` 同 `NcbLocalizationManager`（建議 SaveManager 行先）

## 快速開始

### 靜態 UI 文字
1. 喺 TMPro 物件加上 `NcbLocalizedTMP` component
2. 填 **Localization Key**（例如 `weapon.pistol.name`）

### 程式碼取翻譯
```csharp
var text = NcbLocalizationManager.Instance.Get("ui.pickup_full");
var formatted = NcbLocalizationManager.Instance.Get("ui.pickup_full_named", weaponName);
```

### 切換語言
```csharp
NcbLocalizationManager.Instance.SetLanguage("zh_TR");
```

## CSV 格式

位置：`NcbLocalization/Data/Resources/NcbLocalization.csv`

```
key,en,zh_TR,zh_CN,ja
weapon.pistol.name,"Pistol","手槍","手枪","ピストル"
ui.pickup_full,"Inventory full!","背包已滿！","背包已满！","インベントリがいっぱい！"
```

- 加新語言：加一欄
- 逗號 / 引號：用 `"` 包住值，入面嘅 `"` 寫成 `""`
- `{0}` `{1}`： runtime 用 `Get(key, arg0, arg1)` 填入

## 編輯器工具

| 選單 | 功能 |
|------|------|
| `Tools → Ncb → Localization → Open CSV` | 打開翻譯表資料夾 |
| `Window → Ncb → Localization Editor` | 表格式編輯翻譯 |
| `Tools → Ncb → Save File → Open Save Folder` | 搵存檔位置 |

## 檔案結構

```
NcbLocalization/
├── Scripts/
│   ├── NcbLocalizationManager.cs
│   ├── NcbLocalizedTMP.cs
│   ├── NcbLocalizationCSVParser.cs
│   └── NcbOptionsMenuLanguage.cs   ← 需要 NeoFPS
├── Data/Resources/
│   └── NcbLocalization.csv
└── Editor/
    ├── NcbLocalizationEditorWindow.cs
    └── NcbLocalizedTMPEditor.cs

NcbSave/
├── Scripts/
│   └── NcbSaveManager.cs
└── Editor/
    └── NcbSaveEditorTools.cs
```

## License

MIT
