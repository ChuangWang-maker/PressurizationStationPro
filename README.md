# 加压站 SCADA 监控系统

基于 C# / WinForms (.NET Framework 4.8) 开发的加压站工业上位机监控系统，面向西门子 S7-200 SMART PLC，集成工艺参数实时采集、设备远程控制、视频监控、历史数据存储与导出、分时段统计报表及分级权限管理。

> **成品安装包下载**：前往 [Releases](https://github.com/ChuangWang-maker/PressurizationStationPro/releases) 页面下载最新安装程序（`v1.0.0`）。

---

## 界面预览

### 主监控界面（动态演示）

![主界面演示](docs/images/demo.gif)

### 主要功能页面

| 系统参数设置                           | 历史数据查询                             |
|:--------------------------------:|:----------------------------------:|
| ![系统参数设置](docs/images/param.png) | ![历史数据查询](docs/images/history.png) |

| 数据统计报表                            | 用户与权限管理                          |
|:---------------------------------:|:--------------------------------:|
| ![数据统计报表](docs/images/report.png) | ![用户与权限管理](docs/images/user.png) |

---

## 核心功能

- **实时监控与设备控制**
  - 通过以太网对接西门子 S7-200 SMART PLC，周期性采集进出水温度、水箱液位/压力等工艺参数，驱动自定义 GDI+ 仪表盘与管道流动动画实时刷新
  - 支持循环泵 / 进水泵启停控制、阀门设定及系统复位，内置断线检测与开关状态防误触回滚机制
- **视频监控集成**
  - 基于 AForge.NET 接入本地 / 现场摄像头，在主界面实时显示视频画面
- **历史数据查询、导出与打印**
  - 使用 SQLite 本地数据库按周期自动归档运行数据
  - 支持按时间区间检索历史记录，使用 MiniExcel 一键导出 `.xlsx` / `.csv`，支持表格直接打印与预览
- **分时段统计报表**
  - 支持小时报表（60 段）与日报表（24 段）的平均值、最大值、最小值统计
  - 后台多线程并发查询并按时间序合并，保持界面响应流畅；支持报表导出与打印
- **用户与权限管理**
  - 角色分级权限控制（管理员 / 工程师 / 操作员）：设备控制需登录，参数配置限制操作员，用户管理仅管理员可用
  - 用户密码采用 DES 加密存储，支持账号的增、删、改、查
- **参数配置持久化**
  - PLC 通信参数（IP、CPU 类型、机架/插槽）、开机启动、息屏/注销时间及摄像头设备集中配置并持久化至本地配置文件

---

## 技术栈

| 类别     | 技术 / 组件                                     |
|:------ |:------------------------------------------- |
| 开发框架   | C# / WinForms / .NET Framework 4.8          |
| 界面与控件  | GDI+ 自绘工控控件库（仪表盘、开关、水流管道等）                  |
| PLC 通信 | 西门子 S7 协议（S7-200 SMART，TCP/IP）              |
| 本地存储   | SQLite + INI 配置文件                           |
| 报表与办公  | MiniExcel（Excel/CSV 导出）、PrintDocument（表格打印） |
| 视频采集   | AForge.NET（Video / DirectShow）              |
| 打包部署   | NSIS（生成标准 Windows 安装/卸载程序）                  |

---

## 项目结构

```text
PressurizationStationPro/
├── OEM.PressurizationStationPro.sln   # Visual Studio 解决方案
├── OEM.PressurizationStationPro/      # 主程序（界面层 / 数据层 / 通信层 / 实体层 / 工具库）
├── xbd.ControlLib/                    # GDI+ 自绘工控控件库
├── xbd.s7netplus/                     # 西门子 S7 协议通信库
└── xbd.DataConvertLib/                # 字节序与数据类型转换库
```

---

## 安装与运行

### 方式一：直接安装成品（推荐）

1. 在 [Releases](https://github.com/ChuangWang-maker/PressurizationStationPro/releases) 下载 `PressStationMonitor-v1.0.0-Setup.exe`
2. **右键 → 以管理员身份运行**完成安装（默认路径 `D:\PressStationMonitor`）
3. 安装完成后，日常使用直接双击桌面快捷方式运行即可（无需管理员权限）

### 方式二：源码编译运行

**环境要求**

- Windows 10 / 11
- Visual Studio 2019 / 2022（勾选 `.NET 桌面开发` 工作负载）
- .NET Framework 4.8 开发包

**步骤**

1. 克隆仓库并用 Visual Studio 打开 `OEM.PressurizationStationPro.sln`
2. 确认所有项目的目标框架为 `.NET Framework 4.8`，直接执行 **生成解决方案（Build）**
3. 按 `F5` 启动程序；如需连接实机 PLC，在「系统参数设置」中配置 PLC IP（默认 `192.168.1.150`）
