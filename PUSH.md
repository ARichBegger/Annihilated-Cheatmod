# 仓库状态与维护

## 当前状态

本仓库已完整初始化并推送到 `main` 分支，包含：

- 三个独立 Mod 的源码（`mods/*/src/`）
- 三个一键安装包 ZIP（`mods/*/dist/*.zip`，可直接下载安装）
- 每个 Mod 的 README、NOTICE（致谢与反编译声明）、Install.bat
- 根目录 README、CREDITS、LICENSE（MIT）、docs/CHANGELOG

## 后续维护流程

修改源码后：

```bash
cd "E:/WorkBuddyFiles/2026-12-09-22-17-32/mod-project/tweaks/github-release"
# 1. 改源码 / 文档
# 2. 重新编译（各 mod 的 src/*.csproj），把新 DLL 放进对应 package/Mods/
# 3. 重新打包 dist/*.zip
# 4. 提交并推送
git add -A
git commit -m "说明改动"
git push origin main
```

注意：Windows 凭据管理器已保存认证，无需每次登录。

## 发布 Release（可选）

把三个 `dist/*.zip` 作为 GitHub Release 附件上传（tag 如 `v1.0.0`），
方便用户在 Releases 页面直接下载。仓库内已保留 ZIP 副本，即使不建 Release 也能通过
`mods/*/dist/` 下载。

## 致谢与协议

见 `CREDITS.md` 与各 Mod 的 `NOTICE.md`。源码 MIT 许可，见 `LICENSE`。
