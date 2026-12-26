<div align="center">
  <img src="icon.png" width="112" alt="PulseOverlay Icon" />
  <h1>Pulse 性能小窗 (PulseOverlay)</h1>
  <p>一个超轻量、极简、不打扰使用的 Windows 桌面性能悬浮小胶囊</p>
  <p>
    <img src="https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-blue" alt="Platform" />
    <img src="https://img.shields.io/badge/runtime-.NET%20Framework%204.x%20(内置)-green" alt="Runtime" />
    <img src="https://img.shields.io/badge/dependencies-0-orange" alt="Dependencies" />
    <img src="https://img.shields.io/badge/license-MIT-brightgreen" alt="License" />
  </p>
</div>

![实机效果预览](docs/preview.png)

实时显示 **CPU 占用率**、**内存占用率** 和 **屏幕实时帧率（FPS）**。

平时只是右上角一根窄窄的深色半透明胶囊；鼠标移上去才滑出关闭叉号；按住身体可以随便拖动，松手自动记住位置。原生 C# 单文件编写，无第三方运行库依赖，双击即用，不弹黑框，不需要管理员权限。

## ✨ 特性

- **三项实时指标**：CPU 百分比、物理内存百分比、桌面实时合成帧率。
- **真逐像素半透明**：基于 Win32 分层窗口（`UpdateLayeredWindow`）+ GDI+ 高质量绘制，原生 PerMonitorV2 DPI 适配，高分屏/缩放屏下文字锐利不发虚。
- **置顶且零打扰**：`WS_EX_NOACTIVATE` + `ShowWithoutActivation`，点击和拖动全程**不抢当前软件或游戏的前台焦点**。
- **小体积低负担**：exe 仅约 **100 KB**，物理内存占用约 **10 MB**，CPU 占用约 **0.2%**，后台无服务、无托盘常驻垃圾。
- **悬停出叉，一键彻底关闭**：鼠标悬停胶囊向左平滑展开露出圆形叉号，移到叉号上立即变红高亮，点一下进程完全退出。
- **自由拖动与位置记忆**：左键按住胶囊任意位置直接拖动，位置自动保存在本地，重启恢复上次位置；单实例互斥锁保证重复双击不会开出多个。
- **开机自启动（可选）**：不写注册表，通过系统标准「启动」文件夹快捷方式实现，用户可在任务管理器随时禁用或移除。

## 🚀 快速开始（免编译）

1. 前往本仓库的 **[Releases 下载页](https://github.com/zh895095-creator/PulseOverlay/releases/latest)**，下载 `PulseOverlay-v1.0.0-win-x64.zip`。
2. 解压后双击 `PulseOverlay.exe` 即可运行，默认出现在屏幕右上角（略低于顶边，避开窗口右上角的最小化/关闭按钮）。
3. 压缩包内附带了详细的中文 `使用说明.txt`。

## 🖱️ 交互说明

| 操作 | 效果 |
| --- | --- |
| 双击 exe | 打开小窗，出现在右上角或上次拖动的位置（已运行则不会重复开启） |
| 鼠标移到胶囊上 | 胶囊向左平滑展开，右侧露出圆形叉号 |
| 鼠标移到叉号上 | 叉号圆圈变红高亮，光标变为手型 |
| 左键点击叉号 | 彻底关闭程序，无后台残留 |
| 按住胶囊身体拖动 | 自由拖动位置，光标变为十字箭头，不抢前台窗口焦点；松手自动保存位置 |

**恢复默认右上角位置**：先点叉关闭小窗，删除 `%LOCALAPPDATA%\Programs\PulseOverlay\position.ini`，再次双击打开即可。

**开机自启动**：按 `Win + R` 输入 `shell:startup` 回车，把 exe 的快捷方式放进打开的文件夹即可。想取消时删除该快捷方式（或在任务管理器「启动应用」中禁用）。

## 🛠️ 从源码编译（无需安装 Visual Studio）

Windows 10/11 自带 .NET Framework 4.x 的 C# 编译器（`csc.exe`），本项目的 `build.ps1` 直接调用它完成编译。

先克隆仓库（或直接下载源码 zip 解压）：

```powershell
git clone https://github.com/zh895095-creator/PulseOverlay.git
cd PulseOverlay
```

在仓库根目录打开 PowerShell 执行：

```powershell
# 1. 只编译到当前目录下的 dist\（不安装到系统）
powershell -ExecutionPolicy Bypass -File .\build.ps1

# 2. 编译并安装到 %LOCALAPPDATA%\Programs\PulseOverlay，同时创建桌面快捷方式
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Install

# 3. 编译安装 + 创建桌面快捷方式 + 开启开机自启动
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Install -Startup
```

编译入口为 WinExe（窗口程序），运行时不会弹出命令行黑框。应用清单已内置 PerMonitorV2 DPI 感知和 `asInvoker`（不要求管理员提权）。

## 🔍 实现原理

全部代码都在单个 `PulseOverlay.cs`（约 1200 行）中，仅引用系统自带的 `System.dll`、`System.Drawing.dll`、`System.Windows.Forms.dll`。

- **CPU 占用率**：调用 Win32 `GetSystemTimes` 采样空闲/内核/用户时间差计算，避开 `PerformanceCounter` 在中文系统下的计数器名称本地化问题。首次采样阻塞 220ms 获取真实基准值，后续 500ms 定时器平滑更新（EMA 平滑）。
- **内存占用率**：调用 `GlobalMemoryStatusEx` 读取 `dwMemoryLoad`。
- **屏幕实时帧率**：通过原生 COM vtable 调用 **DXGI Desktop Duplication**（不依赖 SharpDX 等第三方封装库），在后台 `BelowNormal` 优先级线程循环 `AcquireNextFrame`，累加 `AccumulatedFrames` 计算桌面合成器实际输出的新帧数。不做纹理回读拷贝，开销极低。
  - **为什么桌面静止时 FPS 会掉下来？** Windows 桌面合成器（DWM）在画面没变化时不会重复合成新帧（省电策略）。本工具统计的是“真实发生的新画面帧数”，所以桌面静止时帧率下降甚至接近 0 属于正常现象；拖动窗口、移动鼠标、运行程序时会立刻回升到屏幕刷新率（如 120Hz/144Hz）。如果系统接口初始化失败或独占全屏受限，会回退显示显示器标称刷新率并定期重连。
- **置顶与半透明渲染**：窗体样式 `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED`，每次将绘制好的 32 位预乘 Alpha 位图通过 `UpdateLayeredWindow` 推给系统合成器。
- **交互命中**：用鼠标捕获（`SetCapture`）实现流畅拖动，拖出窗口边界也不丢鼠标事件；`WM_LBUTTONUP` 时按最终光标位置精确结算位移并写入 `position.ini`；悬停动画用 25ms 定时器插值 `_hoverT` 平滑过渡。

## 📂 目录结构

```text
PulseOverlay/
├── PulseOverlay.cs          # 全部主程序源码（C# 5 兼容语法）
├── PulseOverlay.manifest    # PerMonitorV2 DPI 感知 / asInvoker 应用清单
├── build.ps1                # 一键编译与安装脚本（支持 -Install 与 -Startup）
├── Pulse.ico                # 多尺寸专属图标（已嵌入 exe 和桌面快捷方式）
├── icon.png                 # 256x256 图标 PNG
├── make_icon.py             # 图标生成脚本（可选，需 Python + Pillow）
├── docs/
│   └── preview.png          # 效果预览图
├── LICENSE                  # MIT 开源协议
└── README.md
```

如需重新生成图标（非必需，仓库已自带 `Pulse.ico`）：

```powershell
py -m pip install pillow
py .\make_icon.py
```

## 📄 开源协议

本项目基于 [MIT License](LICENSE) 开源。你可以自由使用、复制、修改、分发，甚至用于商业用途，只需保留原始版权声明。

## 📄 English Summary (Brief)

**PulseOverlay** is a tiny, lightweight, always-on-top Windows desktop performance pill written in pure C# (Win32 layered window + GDI+ + DXGI Desktop Duplication). It shows real-time **CPU %**, **RAM %**, and **screen frame rate (FPS)** with zero third-party dependencies (~100 KB exe, ~10 MB working set).

- **Drag** anywhere on the capsule to move it (position is saved automatically, never steals window focus).
- **Hover** to reveal a close button; move onto it (turns red) and click **×** to exit completely.
- **Build** with the built-in Windows .NET Framework compiler — no Visual Studio or NuGet required:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\build.ps1 -Install -Startup
  ```
  (`-Startup` is optional and adds a shortcut to the user's Startup folder.)

Licensed under the [MIT License](LICENSE).