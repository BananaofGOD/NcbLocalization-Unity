# 上傳到 GitHub

## 步驟

1. **喺 GitHub 建立新 Repository**
   - 去 https://github.com/new
   - 例如名：`NcbLocalization-Unity`
   - 唔好勾「Initialize with README」（我哋已經有）

2. **喺本機執行（PowerShell 或 CMD）：**
   ```powershell
   cd D:\UnityProject\UltraShit\NcbLocalization-Package

   git init
   git add .
   git commit -m "Initial: NcbLocalization + NcbSave package"
   git branch -M main
   git remote add origin https://github.com/你的用戶名/NcbLocalization-Unity.git
   git push -u origin main
   ```

3. 將上面嘅 `你的用戶名` 改成你嘅 GitHub 用戶名。

## 之後其他 Project 點用

- **方法 A**：Clone 落嚟，將 `NcbLocalization` 同 `NcbSave` 複製去新專案嘅 `Assets/`
- **方法 B**：用 Git Submodule 引入
- **方法 C**：Unity Package Manager 用 `https://github.com/你/ncb-localization.git` 引入（需要 package.json）
