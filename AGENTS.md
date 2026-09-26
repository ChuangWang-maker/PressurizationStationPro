# OEM.PressurizationStationPro — 加压站上位机（学习项目）

跟着网上教程逐步敲的学习项目：改动跟着教程走向小步跟进，教程之外的重构、抽象、工程化一律不做。

讲解代码时先说它在项目中的作用，再把关键概念和推导逐步讲清，尤其要说明地址、单位、类型和参数之间的关系，并用当前项目的具体数据举例；按用户当前进度控制底层细节。

## 结构

- `OEM.PressurizationStationPro/` — 主程序（WinForms WinExe，.NET Framework 4.8），入口 `Program.cs` → `FrmMain`
- `xbd.ControlLib/` — GDI+ 自绘控件库（Class Library，.NET Framework 4.8；2026-09 从 4.6 改来，因笔记本装不了 4.6 目标包；主程序经 ProjectReference 引用；库代码仍按 4.6 及以下 API 写，便于回退）
- 两个 csproj 均为旧式（非 SDK 风格）：新增 `.cs` / `.resx` 必须同步登记进对应 csproj 的 `<Compile>` / `<EmbeddedResource>`，否则不参与编译
- 素材图片物理放在 `OEM.PressurizationStationPro/bin/Debug/Image/`（教程布局，经 .gitignore 例外纳入 git）；图片缺失时编译报 resx MSB3103

## 文件与编码

- 源文件一律 UTF-8 with BOM + CRLF，新建文件保持一致（无 BOM 时中文注释在编译链下会乱码）
- WinForms 三件套：`控件.cs` + `控件.designer.cs` + `控件.resx`；控件库的 designer 文件名用小写 `designer.cs`（现有 `xbdState.Designer.cs` 是历史例外）

## 控件库编写模式（xbd.ControlLib）

- 控件类以 `xbd` 前缀命名，partial class，直接继承 `UserControl`；需要圆角/边框/填充/双缓冲的继承 `xbdControlBase`
- 对外属性打 `[Browsable(true)] [Category("自定义属性")] [Description("...")]`，setter 里调 `Refresh()` 触发重绘
- 绘制全部在 OnPaint 里用 GDI+ 自绘，动画效果用 WinForms Timer 驱动
