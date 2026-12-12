# GitHub 推送说明

本地仓库已初始化并完成 2 个提交（`main` 分支），内容包含三个独立 Mod 的源码、安装脚本、文档、致谢与预编译 ZIP。

## 情况说明

GitHub 连接器（App 集成）无权**创建仓库**（调用返回 `403 Resource not accessible by integration`），
因此需要你先在 GitHub 网页手动创建一个空仓库，然后任选一种方式推送。

## 方式 A：本地 git push（推荐，可上传 ZIP 二进制）

1. 在 GitHub 网页创建空仓库：`Annihilated-Item-Tweaks`（Public，**不要**勾选添加 README/LICENSE，保持空仓库）。
2. 打开终端执行（Git 已装在你的环境）：

```bash
cd "E:/WorkBuddyFiles/2026-12-09-22-17-32/mod-project/tweaks/github-release"
git remote add origin https://github.com/ARichBegger/Annihilated-Item-Tweaks.git
git push -u origin main
```

若提示认证，使用 Personal Access Token（需要 `repo` 权限）作为密码。

## 方式 B：让 Assistant 通过 GitHub 连接器推送文本文件

创建空仓库后告诉我，我会用连接器把源码/README/NOTICE/bat 等文本文件批量推送。
注意：GitHub 连接器只能传文本，**无法上传 ZIP/DLL 二进制**，
这些文件需通过方式 A 的本地 push 或网页手动上传 Release。

## 建议的 Release 结构

把三个 `dist/*.zip` 作为 GitHub Release 附件上传（tag 例如 `v1.0.0`），
方便用户一键下载安装；仓库本身保留源码与文档。
