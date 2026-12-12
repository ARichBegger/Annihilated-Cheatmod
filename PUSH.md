# 仓库状态与维护

## 当前状态

- 仓库：`https://github.com/ARichBegger/Annihilated-Cheatmod`（`main` 分支）
- Release：[v1.0.0](https://github.com/ARichBegger/Annihilated-Cheatmod/releases/tag/v1.0.0) —— 含三个 ZIP 附件
- 仓库内容：三个独立 Mod 的源码、一键安装包 ZIP、README/NOTICE/Install.bat、CREDITS/LICENSE/CHANGELOG
- 首页 README.md 为中文，英文版在 README.en.md

本地目录（`E:/WorkBuddyFiles/2026-12-09-22-17-32/mod-project/tweaks/`）：

- `github-release/` — **维护基线**（即本仓库，git 工作区）
- `split-mods/` — 构建工作区（各 Mod 的源码/package/dist 源）
- 旧合并版残留（v1.0~v1.6 ZIP、build/、package/、github-repo/）已清理。

## 后续维护流程

1. 在 `split-mods/<Mod>/src/` 修改源码，编译：
   ```bash
   dotnet build split-mods/<Mod>/src/<Project>.csproj -c Release
   ```
2. 把新 DLL 复制到 `split-mods/<Mod>/package/Mods/`，重新打包 `dist/*.zip`。
3. 同步源码/ZIP 到 `github-release/mods/<Mod>/` 与 `github-release/mods/<Mod>/dist/`。
4. 提交并推送：
   ```bash
   cd github-release
   git add -A
   git commit -m "说明改动"
   git push origin main
   ```
5. 若有新版本，用 GitHub API 新建 Release 并上传三个 ZIP（认证走 Windows 凭据管理器的 token）。

注意：Windows 凭据管理器已保存认证，git push 与 GitHub API 均无需每次登录。

## 致谢与协议

见 `CREDITS.md` 与各 Mod 的 `NOTICE.md`。源码 MIT 许可，见 `LICENSE`。
