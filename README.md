<div align="center">
  <img src="icon.png" width="112" alt="PulseOverlay Icon" />
  <h1>Pulse 性能小窗 (PulseOverlay)</h1>
  <p>一个超轻量、高颜值、不打扰使用的 Windows 桌面性能悬浮小胶囊</p>
  <p>
    <img src="https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-blue" alt="Platform" />
    <img src="https://img.shields.io/badge/runtime-.NET%20Framework%204.x%20(内置)-green" alt="Runtime" />
    <img src="https://img.shields.io/badge/dependencies-0-orange" alt="Dependencies" />
    <img src="https://img.shields.io/badge/license-MIT-brightgreen" alt="License" />
  </p>
</div>

![实机渲染预览](docs/preview.png)

实时显示 **CPU 占用率**、**内存占用率**、**GPU 占用率** 和 **屏幕实时帧率（FPS）**，内置 **6 套精美主题**。

平时只是右上角一根窄窄的半透明胶囊；鼠标移上去才滑出关闭叉号；按住身体随便拖动，松手自动记住位置。原生 C# 单文件编写，无第三方运行库依赖，双击即用，不弹黑框，不需要管理员权限。

## 🎨 6 套主题风格

![6 套主题效果对比](docs/themes.png)

| 编号 | 主题名称 | 风格特点 |
| --- | --- | --- |
| 01 | **曜石黑** (`obsidian`) | 经典深色半透明 + 青/紫/橙/蓝四色点缀（默认） |
| 02 | **冰川白** (`glacier`) | 浅色磨砂玻璃质感，适合浅色壁纸或明亮桌面 |
| 03 | **极光夜** (`aurora`) | 墨绿极光玻璃，青绿渐变描边与森林系配色 |
| 04 | **霓虹赛博** (`cyber`) | 暗夜紫底 + 青色到品红横向渐变描边 + 霓虹四色 |
| 05 | **落日琥珀** (`sunset`) | 暖棕琥珀玻璃质感，金琥珀系暖色调 |
| 06 | **隐灰极简** (`mono`) | 半透灰阶配色，平时透明度最低、存在感最小 |

切换主题后自动记忆到 `position.ini`，重启或开机自启后保持上次选择的主题。

## ✨ 特性

- **四项实时指标**：CPU 百分比、物理内存百分比、独立/硬件 GPU 占用百分比、桌面实时合成帧率。
- **GPU 占用精准过滤**：通过 DXGI 枚举真实物理显卡（排除 Microsoft Basic Render Driver 等虚拟/软渲染适配器），使用与语言无关的 PDH 英文计数器路径读取 `\GPU Engine(*)\Utilization Percentage`，在中文/英文系统上都能直接用；按显卡和引擎类型汇总取最忙引擎（与任务管理器口径一致），无需管理员权限。多显卡时显示最忙一张的负载；极端无计数器环境优雅降级显示 `--`。
- **主题随心换**：右键胶囊弹出主题菜单（带主题色卡小图标），或把鼠标悬停在胶囊上**滚动鼠标滚轮**即可上下切换主题；数值区采用固定最小宽度居中绘制，数字在 `1~99` 之间跳动时胶囊宽度不会抖动。
- **真逐像素半透明**：基于 Win32 分层窗口（`UpdateLayeredWindow`）+ GDI+ 高质量绘制，原生 PerMonitorV2 DPI 适配，高分屏/缩放屏下文字锐利不发虚。
- **置顶且零打扰**：`WS_EX_NOACTIVATE` + `ShowWithoutActivation`，拖动、右键切主题全程**不抢当前软件或游戏的前台焦点**；右键菜单关闭后还会把焦点还给原来的应用。
- **小体积低负担**：单文件 exe 约 **110 KB**，无第三方 DLL、无托盘残留、无后台服务。
- **悬停出叉，一键彻底关闭**：鼠标悬停胶囊向左平滑展开露出圆形叉号（紧贴段组，绝不压数字），移到叉号上立即变珊瑚红高亮，点一下进程完全退出（包括后台 GPU/FPS 采样线程一并停止）。
- **自由拖动与位置记忆**：左键按住胶囊任意位置直接拖动，右缘与顶边位置自动保存到本地 `position.ini`；单实例互斥锁保证重复双击不会开出多个。
- **菜单内一键开关开机自启动**：右键菜单勾选/取消「开机自动启动」，不需要写注册表，通过系统标准「启动」文件夹快捷方式实现，也可在任务管理器中随时管理。
- **右键菜单一键恢复右上角**：右键「恢复右上角默认位置」即可复位。

## 🚀 快速开始（免编译）

1. 前往本仓库的 **[Releases 下载页](https://github.com/zh895095-creator/PulseOverlay/releases/latest)**，下载最新版 `PulseOverlay-v1.1.0-win-x64.zip`（或点击 `releases/latest` 后列表中的 zip）。
2. 解压后双击 `PulseOverlay.exe` 即可运行。默认出现在屏幕右上角；如果之前用过并拖动过，会保留在原来的位置。
3. 想开机自动打开，在小窗上**右键 → 勾选「开机自动启动」**即可。

## 🖱️ 交互说明

| 操作 | 效果 |
| --- | --- |
| 双击 exe | 打开小窗，出现在右上角或上次保存的位置（已运行则不会重复开启） |
| 鼠标移到胶囊上 | 胶囊向左平滑展开，右侧露出圆形叉号 |
| 鼠标移到叉号上 | 叉号圆圈变红高亮，光标变为手型 |
| 左键点击叉号 | 彻底关闭程序，无后台残留 |
| 按住胶囊身体左键拖动 | 自由拖动位置，光标变为十字箭头，不抢前台焦点；松手自动保存位置与当前主题 |
| **鼠标悬停在胶囊上滚动滚轮** | 向下滚切换下一套主题，向上滚切换上一套主题（触控板双指滑动也可） |
| **右键点击胶囊** | 弹出主题风格菜单（6 套主题单选切换）、恢复右上角默认位置、开机自动启动开关、退出小窗 |

**手动恢复默认右上角位置**：右键选「恢复右上角默认位置」即可；也可先关闭小窗，删除 exe 同级目录下的 `position.ini`，再次双击打开。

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

全部代码都在单个 `PulseOverlay.cs` 中（C# 5 语法），仅引用系统自带的 `System.dll`、`System.Drawing.dll`、`System.Windows.Forms.dll`。

- **CPU 占用率**：调用 Win32 `GetSystemTimes` 采样空闲/内核/用户时间差计算，避开 `PerformanceCounter` 在中文系统下的计数器名称本地化问题，500ms 定时器 EMA 平滑。
- **内存占用率**：调用 `GlobalMemoryStatusEx` 读取 `dwMemoryLoad`。
- **GPU 占用率**：
  - 先在后台通过 `D3D11CreateDevice` + `IDXGIAdapter::GetDesc` 获取物理显卡的 LUID（本地标识符）白名单（过滤 `DXGI_ADAPTER_FLAG_SOFTWARE` 和显存为 0 的软渲染器）。
  - 后台独立线程（普通优先级，避开 PDH perflib 枚举锁在 `BelowNormal` 下的优先级反转）通过 `pdh.dll` 的 `PdhOpenQueryW` / `PdhAddEnglishCounterW` 打开英文计数器 `\GPU Engine(*)\Utilization Percentage`。
  - 每 850ms 执行 `PdhCollectQueryData` + `PdhGetFormattedCounterArrayW`（`PDH_FMT_DOUBLE`），按实例名中的 LUID 与 `engtype`（如 `3D`、`VideoDecode`）分组求和、每组封顶 100，取所有组最大值。首次预热约 1.5~2.5 秒，之后每次采样仅数毫秒，UI 线程零阻塞。
- **屏幕实时帧率**：通过原生 COM vtable 调用 **DXGI Desktop Duplication**（不依赖 SharpDX 等第三方封装库），在后台 `BelowNormal` 优先级线程循环 `AcquireNextFrame`，累加 `AccumulatedFrames` 计算桌面合成器实际输出的新帧数。不做纹理回读拷贝，开销极低。
  - **为什么桌面静止时 FPS 会掉下来？** Windows 桌面合成器（DWM）在画面没变化时不会重复合成新帧（省电策略）。本工具统计的是“真实发生的新画面帧数”，所以桌面静止时帧率下降甚至接近 0 属于正常现象；拖动窗口、移动鼠标、运行程序时会立刻回升到屏幕刷新率（如 120Hz/144Hz）。如果系统接口初始化失败或独占全屏受限，会回退显示显示器标称刷新率并定期重连。
- **置顶与半透明渲染**：窗体样式 `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED`，每次将绘制好的 32 位预乘 Alpha 位图通过 `UpdateLayeredWindow` 推给系统合成器。
- **交互命中与右键菜单**：用鼠标捕获（`SetCapture`）实现流畅拖动；自定义 `ToolStripProfessionalRenderer` 让右键菜单跟随当前主题配色（深色毛玻璃或浅色磨砂），鼠标移出胶囊但菜单展开时胶囊保持展开，菜单关闭后归还前台焦点。

## 📂 目录结构

```text
PulseOverlay/
├── PulseOverlay.cs          # 全部主程序源码（C# 5 兼容语法）
├── PulseOverlay.manifest    # PerMonitorV2 DPI 感知 / asInvoker 应用清单
├── build.ps1                # 一键编译与安装脚本（支持 -Install 与 -Startup）
├── 使用说明.txt             # 给普通用户的中文说明（打包进 Release zip）
├── Pulse.ico                # 多尺寸专属图标（已嵌入 exe 和桌面快捷方式）
├── icon.png                 # 256x256 图标 PNG
├── make_icon.py             # 图标生成脚本（可选，需 Python + Pillow）
├── docs/
│   ├── preview.png          # 效果预览图
│   └── themes.png           # 6 套主题对比图
├── LICENSE                  # MIT 开源协议
└── README.md
```

## 📄 开源协议

本项目基于 [MIT License](LICENSE) 开源。你可以自由使用、复制、修改、分发，甚至用于商业用途，只需保留原始版权声明。

## 📄 English Summary (Brief)

**PulseOverlay** is a tiny, lightweight, always-on-top Windows desktop performance pill written in pure C# (Win32 layered window + GDI+ + DXGI Desktop Duplication + PDH GPU counters) with zero third-party dependencies.

- **Metrics**: **CPU %**, **RAM %**, **GPU %** (physical GPU LUID-filtered, language-neutral PDH counters, Task Manager-style engine-type max) and **screen frame rate (FPS)**.
- **6 built-in themes** (Obsidian, Glacier, Aurora, Cyber Neon, Sunset Amber, Ghost Mono): switch via **right-click menu** or **mouse wheel while hovering** the pill; theme choice and position persist across restarts.
- **Drag** anywhere on the capsule to move it (never steals window focus); **hover** to reveal the close button (turns red on hover) and click **×** to exit completely; toggle startup launch or reset position from the right-click menu.
- **Build** with the built-in Windows .NET Framework compiler — no Visual Studio or NuGet required:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\build.ps1 -Install -Startup
  ```

Licensed under the [MIT License](LICENSE).
