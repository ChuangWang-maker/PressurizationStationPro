# OEM.PressurizationStationPro — 加压站上位机（学习项目）

跟着网上教程逐步敲的学习项目：改动跟着教程走向小步跟进，教程之外的重构、抽象、工程化一律不做。

## 结构

- `OEM.PressurizationStationPro/` — 主程序（WinForms WinExe，.NET Framework 4.8），入口 `Program.cs` → `FrmMain`
- `xbd.ControlLib/` — GDI+ 自绘控件库（Class Library，.NET Framework 4.8；2026-09 从 4.6 改来，因笔记本装不了 4.6 目标包；主程序经 ProjectReference 引用；库代码仍按 4.6 及以下 API 写，便于回退）
- 两个 csproj 均为旧式（非 SDK 风格）：新增 `.cs` / `.resx` 必须同步登记进对应 csproj 的 `<Compile>` / `<EmbeddedResource>`，否则不参与编译
- 素材图片物理放在 `OEM.PressurizationStationPro/bin/Debug/Image/`（教程布局，经 .gitignore 例外纳入 git）；图片缺失时编译报 resx MSB3103

## 两台开发机与构建

- 笔记本（自己的机器）：VS2026 Community，`D:\develop`，屏幕 150% 缩放
- 台式机（公司的机器）：VS2022 Professional，E 盘

MSBuild 路径不同（Git Bash 下 `/p:` 会被转义成路径，用 `-p:`）：

```bash
# 笔记本
"/d/develop/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe" OEM.PressurizationStationPro.sln -p:Configuration=Debug

# 台式机
"/e/Program Files/Microsoft Visual Studio/2022/Professional/MSBuild/Current/Bin/MSBuild.exe" OEM.PressurizationStationPro.sln /p:Configuration=Debug
```

笔记本的 WinForms 设计器要先把 VS 切到 100% 缩放再用（启动横幅一键重启，或 devenv 兼容性 → 更改高 DPI 设置 → 系统(增强)）；150% 下保存窗体会把全部坐标按 1.5 倍写回文件，污染台式机上的布局。

## 两机同步

单一 git 历史：两台机器是同一仓库的两个克隆，换机前先 commit。新机器第一次获取：`git clone https://github.com/ChuangWang-maker/PressurizationStationPro.git`（自动创建同名文件夹，私有仓库首次会弹浏览器登录 GitHub 授权）；之后日常 `git push` / `git pull`——开工先 pull，收工 add+commit+push。**禁止**在任何一边重新 `git init` 另起一套历史——那会把两边变成不相干仓库，合并时全部文件冲突。

远端不可用时的兜底：`git bundle create p.bundle master` 打出单文件（含全部历史），U盘/微信传；对端已有仓库时 `git pull <bundle实际文件名> master`，全新机器 `git clone p.bundle 目录名`（微信会给重名文件加“(1)”后缀，路径以实际文件名为准）。

## 文件与编码

- 源文件一律 UTF-8 with BOM + CRLF，新建文件保持一致（无 BOM 时中文注释在编译链下会乱码）
- WinForms 三件套：`控件.cs` + `控件.designer.cs` + `控件.resx`；控件库的 designer 文件名用小写 `designer.cs`（现有 `xbdState.Designer.cs` 是历史例外）

## 控件库编写模式（xbd.ControlLib）

- 控件类以 `xbd` 前缀命名，partial class，直接继承 `UserControl`；需要圆角/边框/填充/双缓冲的继承 `xbdControlBase`
- 对外属性打 `[Browsable(true)] [Category("自定义属性")] [Description("...")]`，setter 里调 `Refresh()` 触发重绘
- 绘制全部在 OnPaint 里用 GDI+ 自绘，动画效果用 WinForms Timer 驱动
