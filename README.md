# 更具挑战性的冒险

**English name:** A More Challenging Adventure

一个用于 **Hollow Knight: Silksong** 的 BepInEx 难度调整 mod。它让敌人更有威胁，但避免前期被 `x2` 倍率过度惩罚。

A BepInEx difficulty-tuning mod for **Hollow Knight: Silksong**. It makes enemies more threatening without making the early game feel unfair through a blunt `x2` damage multiplier.

## 功能 / Features

中文：

- 敌人伤害固定 `+1`。
- 原本 1 点伤害的敌人现在造成 2 点伤害。
- 原本 2 点伤害的敌人现在造成 3 点伤害。
- 敌人血量默认提高到 `1.25x`。
- 只增强 `HazardType.ENEMY`，不会增强尖刺、酸、坑、熔岩等环境伤害。
- 可通过配置文件调整伤害加成和血量倍率。

English:

- Adds a flat `+1` bonus to enemy damage.
- Enemies that originally dealt 1 damage now deal 2.
- Enemies that originally dealt 2 damage now deal 3.
- Enemy HP is increased to `1.25x` by default.
- Only scales `HazardType.ENEMY`; spikes, acid, pits, lava, and other environmental hazards are not boosted.
- Damage bonus and HP multiplier are configurable.

## 安装 / Installation

中文：

1. 安装 BepInEx 5 x64 到 Silksong 游戏根目录。
2. 构建或下载 `CodexEnemyEnhancer.dll`。
3. 把 DLL 放到：

```text
Hollow Knight Silksong\BepInEx\plugins\
```

4. 启动游戏一次，配置文件会生成在：

```text
Hollow Knight Silksong\BepInEx\config\codex.silksong.enemyenhancer.cfg
```

English:

1. Install BepInEx 5 x64 into the Silksong game root.
2. Build or download `CodexEnemyEnhancer.dll`.
3. Place the DLL in:

```text
Hollow Knight Silksong\BepInEx\plugins\
```

4. Launch the game once. The config file will be generated at:

```text
Hollow Knight Silksong\BepInEx\config\codex.silksong.enemyenhancer.cfg
```

## 配置 / Configuration

默认配置：

Default configuration:

```ini
[Enemy]
FlatDamageBonus = 1
HealthMultiplier = 1.25
ScaleForwardedDamageParts = false
```

中文：

- `FlatDamageBonus`：敌人伤害固定加成。设置为 `1` 时，1 伤变 2 伤，2 伤变 3 伤。
- `HealthMultiplier`：敌人血量倍率。默认 `1.25`。
- `ScaleForwardedDamageParts`：是否给会转发伤害的敌人部件也加血。默认 `false`，避免部分 Boss 部件被重复增强。

English:

- `FlatDamageBonus`: Flat bonus added to enemy damage. With `1`, 1-damage enemies deal 2 and 2-damage enemies deal 3.
- `HealthMultiplier`: Enemy HP multiplier. Default is `1.25`.
- `ScaleForwardedDamageParts`: Whether to also scale HP for damage-forwarding enemy parts. Default is `false` to avoid over-buffing some boss parts.

## 构建 / Build

中文：

在 PowerShell 中运行：

```powershell
$env:SILKSONG_DIR = "E:\SteamLibrary\steamapps\common\Hollow Knight Silksong"
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

输出文件：

```text
dist\CodexEnemyEnhancer.dll
```

English:

Run in PowerShell:

```powershell
$env:SILKSONG_DIR = "E:\SteamLibrary\steamapps\common\Hollow Knight Silksong"
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Output:

```text
dist\CodexEnemyEnhancer.dll
```

## 发布 / Publishing

中文：

GitHub 发布步骤见 [docs/PUBLISH.md](docs/PUBLISH.md)。建议仓库提交源码和配置示例，编译出的 `CodexEnemyEnhancer.dll` 作为 GitHub Release 附件发布。

English:

See [docs/PUBLISH.md](docs/PUBLISH.md) for GitHub publishing steps. The recommended layout is to commit source code and sample config, then publish the built `CodexEnemyEnhancer.dll` as a GitHub Release asset.

## 卸载 / Uninstall

中文：

删除：

```text
Hollow Knight Silksong\BepInEx\plugins\CodexEnemyEnhancer.dll
```

English:

Delete:

```text
Hollow Knight Silksong\BepInEx\plugins\CodexEnemyEnhancer.dll
```

## 兼容性说明 / Compatibility Notes

中文：

- 这个 mod 使用 Harmony patch `HeroController.TakeDamage` 和 `HealthManager.OnAwake`。
- 如果其他 mod 也修改敌人伤害或敌人 HP，可能出现叠加或冲突。
- 本仓库不包含 BepInEx、Harmony、Unity 或游戏程序集；构建时需要从本机游戏目录引用它们。

English:

- This mod uses Harmony patches on `HeroController.TakeDamage` and `HealthManager.OnAwake`.
- Other mods that change enemy damage or enemy HP may stack or conflict.
- This repository does not include BepInEx, Harmony, Unity, or game assemblies. The build script references them from your local game installation.

## 许可证 / License

中文：

当前未选择开源许可证。除非仓库所有者之后添加许可证，否则默认保留全部权利。

English:

No open-source license has been selected yet. Unless the repository owner adds a license later, all rights are reserved by default.
