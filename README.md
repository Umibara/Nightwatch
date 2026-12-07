# NightWatch · 守夜人：最后一杯咖啡

用 C# 和 WinForms 写的像素风小游戏。凌晨三点，deadline 还在前面——接住落下的咖啡补充能量，躲开紫色的「困意」，撑得越久分数越高。

![游戏画面](docs/playing.png)

## 玩法

- 咖啡：加 10 分（乘连击倍率），回 9 点能量
- 困意：扣 18 点能量，连击清零
- 能量随时间流逝，归零就睡着了
- 每 4 次连击提高 0.15 倍倍率，最高 2.8 倍
- 每 200 分升一级，共 9 级，等级越高落得越快

## 操作

| 按键 | 作用 |
| --- | --- |
| A / D 或 ← / → | 左右移动 |
| Enter / 空格 | 开始 |
| P / Esc | 暂停 |
| R | 重开（暂停或结束后） |
| F12 | 保存当前画面 |

## 运行

需要 Windows 和 .NET 10 SDK：

```
dotnet run
```

也可以直接用 Visual Studio 打开 `NightWatch.csproj` 按 F5。

## 离屏截图模式

不弹窗口，直接把三种状态渲染成 PNG：

```
dotnet run -- --shot shots
```

会得到 `01_menu.png`、`02_playing.png`、`03_gameover.png`，README 里的图就是这么来的。

## 实现要点

- WinForms 单窗口，GDI+ 双缓冲；游戏画在 480×320 的 `Bitmap` 上，再用最近邻插值放大到 960×640，保住像素感
- 固定步长 1/120 秒的累加器循环，掉帧时最多补 8 步，避免游戏速度随帧率漂移
- 状态机管理 Menu / Playing / Paused / GameOver，窗口失焦自动暂停
- 计分用连击倍率，掉落速度随等级加快，能量衰减也随之变快
- 粒子、浮动文字、屏幕震动和受击闪白都是即时生成，无素材文件
- 最高分用 `System.Text.Json` 存到程序目录的 `save.json`，读写失败静默忽略

## 目录

```
Program.cs        入口，解析 --shot
GameForm.cs       窗口、输入、固定步长循环、状态机
GameWorld.cs      规则：生成、碰撞、计分、能量
GameRenderer.cs   渲染：城市、灯光、HUD、界面
Entities.cs       Player / FallingItem / Particle / FloatingText
Palette.cs        调色板
PixelArt.cs       程序生成的像素图
ScoreStore.cs     最高分读写
ShotDemo.cs       离屏截图
```

## 截图

| 菜单 | 结束 |
| --- | --- |
| ![菜单](docs/menu.png) | ![结束](docs/gameover.png) |

课程作业，Windows 程序设计课。
