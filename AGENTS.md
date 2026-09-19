# OEM.PressurizationStationPro — 加压站上位机（学习项目）

跟着网上教程逐步敲的学习项目，处于刚起步阶段：改动以教程走向为准小步跟进，不做教程之外的重构、抽象或工程化改造。

## 结构

- `OEM.PressurizationStationPro/` — 主程序（WinForms WinExe，.NET Framework 4.8），入口 `Program.cs` → `FrmMain`
- `xbd.ControlLib/` — GDI+ 自绘控件库（Class Library，.NET Framework 4.8，2026-09 从 4.6 改来——台式机装不了 4.6 目标包；主程序经 ProjectReference 引用；库代码仍按 4.6 及以下 API 写，便于回退）
- 两个 csproj 均为旧式（非 SDK 风格）：新增 `.cs` / `.resx` 文件必须同时登记进对应 csproj 的 `<Compile>` / `<EmbeddedResource>`，否则不会被编译

## 构建

两台开发机，MSBuild 路径不同（Git Bash 下注意：`/p:` 会被转义成路径，要用 `-p:`）：

```bash
# 笔记本（VS2026 Community，D:\develop，自己的机器）
"/d/develop/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe" OEM.PressurizationStationPro.sln -p:Configuration=Debug

# 台式机（VS2022 Professional，E 盘，公司的机器）
"/e/Program Files/Microsoft Visual Studio/2022/Professional/MSBuild/Current/Bin/MSBuild.exe" OEM.PressurizationStationPro.sln /p:Configuration=Debug
```

注意：素材图片在 `OEM.PressurizationStationPro/bin/Debug/Image/`（教程布局，已通过 .gitignore 例外纳入 git；若图片缺失，编译会报 resx MSB3103）。

## 两机同步（公司台式机 VS2022 ↔ 家用笔记本 VS2026）

单一 git 历史，两台机器是同一仓库的两个克隆；**禁止**在任何一边重新 `git init` 另起一套历史，否则两边合并时全部文件冲突。换机前必须先 commit。搬运提交两种方式：

- 私有远端（GitHub：ChuangWang-maker/PressurizationStationPro）：日常 `git push` / `git pull`
- 无托管：`git bundle create p.bundle master` 打出单文件（含全部历史，几 MB），U盘/微信传输；对端已有仓库时 `git pull <bundle实际路径> master`，新机器第一次 `git clone p.bundle 目录名`（微信会自动给重复文件加“(1)”后缀，写路径时以实际文件名为准）


## 文件与编码

- 源文件一律 UTF-8 with BOM + CRLF，新建文件保持一致（无 BOM 时中文注释在编译链下会乱码）
- WinForms 三件套：`控件.cs` + `控件.designer.cs` + `控件.resx`；控件库的 designer 文件名用小写 `designer.cs`（现有 `xbdState.Designer.cs` 是历史例外）

## 控件库编写模式（xbd.ControlLib）

- 控件类以 `xbd` 前缀命名，partial class，直接继承 `UserControl`；需要圆角/边框/填充/双缓冲的继承 `xbdControlBase`
- 对外属性打 `[Browsable(true)] [Category("自定义属性")] [Description("...")]`，setter 里调 `Refresh()` 触发重绘
- 绘制全部在 OnPaint 里用 GDI+ 自绘，动画效果用 WinForms Timer 驱动
