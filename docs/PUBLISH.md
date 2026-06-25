# 发布到 GitHub / Publish to GitHub

本项目名为 **更具挑战性的冒险**。

The project name is **A More Challenging Adventure**.

## 中文

如果你已经安装并登录 GitHub CLI，可以在项目根目录运行：

```powershell
git init
git add .
git commit -m "Initial release"
gh repo create "更具挑战性的冒险" --public --source . --remote origin --push
```

如果你已经在 GitHub 网页上创建了仓库，可以改用：

```powershell
git init
git add .
git commit -m "Initial release"
git branch -M main
git remote add origin https://github.com/<your-user>/<your-repo>.git
git push -u origin main
```

发布二进制文件时，建议先构建：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

然后把 `dist\CodexEnemyEnhancer.dll` 上传到 GitHub Releases，而不是直接提交到仓库。

## English

If GitHub CLI is installed and authenticated, run this from the project root:

```powershell
git init
git add .
git commit -m "Initial release"
gh repo create "更具挑战性的冒险" --public --source . --remote origin --push
```

If you already created the repository on GitHub, use:

```powershell
git init
git add .
git commit -m "Initial release"
git branch -M main
git remote add origin https://github.com/<your-user>/<your-repo>.git
git push -u origin main
```

For binary releases, build first:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Then upload `dist\CodexEnemyEnhancer.dll` to GitHub Releases instead of committing the DLL directly.
