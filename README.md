# DredgeDesign_Civil3DPlugin

<p align="center">
  <strong>基于 Autodesk AutoCAD Civil3D 的疏浚工程设计插件</strong>
</p>

<p align="center">
  <a href="https://github.com/0mao0/Civil3D-DredgeDesignPlugin/blob/main/LICENSE">
    <img src="https://img.shields.io/badge/license-Apache%202.0-blue.svg" alt="License">
  </a>
  <img src="https://img.shields.io/badge/platform-Windows-blue.svg" alt="Platform">
  <img src="https://img.shields.io/badge/.NET%20Framework-4.7.2-purple.svg" alt=".NET Framework">
  <img src="https://img.shields.io/badge/Civil3D-2016-orange.svg" alt="Civil3D">
</p>

---

## 简介

**shiwBIM工具集** 是一款面向水利水电疏浚工程领域的 Autodesk AutoCAD Civil3D 插件，提供从测量数据处理、三维曲面分析、横断面设计到工程量计算的全流程辅助工具。插件以 Ribbon 面板形式集成于 Civil3D 界面中，覆盖疏浚设计日常工作的核心环节。

## 功能概览

### 🏗️ 高程点处理
| 功能 | 命令 | 说明 |
|------|------|------|
| 万点归一 | `shiw-align-TextPoint2Line` | 将文本高程值垂直吸附到指定容差范围内的直线上 |
| 块转文本 | `shiw-transfer-Block2Text` | 将高程块参照转化为文本，支持表面值或属性Z值模式 |
| 文本取反 | `shiw-reverse-textPointElevation` | 将文本表面值取反（如 10 → -10） |
| 文本加减 | `shiw-change-textPointElevation` | 对文本表面值进行整体偏移（抬高/降低） |
| Z值归位 | `shiw-equal-textPoint-zValue2Real` | 将文本属性Z值调整为文本表面值 |
| 点线旋正 | `shiw-rotate-riverMP` | 将内河疏浚测线旋转并投影测量点到垂线上 |
| 导出CSV | `shiw-csv-textPoint` | 将文本点XYZ值输出到CSV文件 |

### 🏔️ 曲面操作
| 功能 | 命令 | 说明 |
|------|------|------|
| 创建曲面 | `_AeccCreateSurface` | 快速创建空曲面 |
| 导出TIN信息 | `shiw-get-TIN-Information` | 提取曲面三角网点信息到DXF与CSV |
| 高程颜色 | `shiw-reverse-surfaceColor-Elevation` | 高程分析颜色转换 |
| 用户等高线 | `shiw-create-Usercontour` | 创建用户指定间距的等高线 |
| 三维超挖 | `shiw-gen-3Ddrege` | 计算三维疏浚的开挖量和超挖量 |
| 平均滩面 | `shiw-gen-3Dmean` | 计算曲面某范围的平均高程或深度值 |
| 包络面 | `shiw-envelopePoints` | 提取多个曲面中的包络面，输出DXF |
| 库容曲线 | `shiw-reservoir` | 计算水库库容曲线 |
| 沉降曲面 | `shiw-gen-settlement-TIN` | 根据Qep结果CSV生成沉降曲面 |
| 疏化曲面 | `shiw_genThinSurface` | 对曲面进行网格疏化 |

### 🛤️ 路线 / 纵断面
| 功能 | 命令 | 说明 |
|------|------|------|
| 路线CAD | `shiw-genAlign_polyline` | 提取路线的原始CAD多段线 |
| 路线CSV | `shiw-exportAlignmentInfo` | 提取路线控制点坐标与线类型 |
| 要素线CSV | `shiw-exportFeatureLine` | 提取要素线三维坐标 |
| 多段线 | `shiw-drawPL` | 根据CSV/TXT文件生成多段线 |
| 纵断平行线 | `shiw-offsetProfile` | 绘制纵断面的平行线（适用于平台线） |
| 深泓线 | `shiw-gen-thalweg` | 根据曲面和路线计算深泓线与滩脊线 |
| 平均滩面DXF | `shiw-exportAverageSurface` | 提取某桩号间的平均滩面，输出DXF |

### 📐 横断面
| 功能 | 命令 | 说明 |
|------|------|------|
| 自动采样线 | `shiw-gen-spLines` | 自动生成采样线（折点处为角平分线） |
| 批改图高 | `shiw-change-SectionView-Heights` | 批量修改横断面图的高程范围 |
| 横断面线 | `shiw-get-Section-Points` | 获取横断面图内任意线信息，导出CSV+DXF |
| 断面分装 | `shiw-install-frame` | 将横断面自动分解装入指定大小的图框 |
| 批装图框 | `shiw-put-shiwframe` | 根据分装结果套图框，自动编排图号 |
| 断面图片 | `shiw-export-section-JPG` | 批量导出断面图为JPG图片 |
| 疏浚BIM设计 | `shiw-goto-DregeAssembly` | 进入疏浚BIM设计界面 |

### 📊 工程量
| 功能 | 命令 | 说明 |
|------|------|------|
| 提取材质 | `shiw-addMaterialList` | 按材质与面代码生成材质列表 |
| 体积报告 | `shiw-read-Volume-xls` | 将体积报告XML转化为可读性较高的总表Excel |

### 📅 施工进度
| 步骤 | 命令 | 说明 |
|------|------|------|
| ① 标准模板 | `shiw-CPlan-excel` | 生成标准施工进度表 |
| ② 进度采样线 | `shiw-CPlan-sampleLines` | 根据进度表生成对应采样线编组 |
| ③ 进度分块表 | `shiw-CPlan-matLists` | 根据采样线生成结构分块表 |
| ④ BRIEF切片 | `shiw-CPlan-BIMsection` | 根据分块表生成BRIEF标准格式文件 |

### 🌊 CFD
| 功能 | 命令 | 说明 |
|------|------|------|
| 粒子 | `shiw-exportCFDLagrange` | 将欧拉场结果转换为拉格朗日场 |
| 浓度场 | `shiw-exportCFDpotency` | 将浓度场转化为标准格式 |
| 转坐标 | `shiw-exchangeCoords` | 常规坐标与WGS84-墨卡托互转 |

### 🔄 河演分析
| 功能 | 命令 | 说明 |
|------|------|------|
| 白化边 | `shiw-exportBoundaries` | 导出曲面的内外边界 |

### 📤 导出
| 功能 | 命令 | 说明 |
|------|------|------|
| BRIEF | `shiw-BIMsection` | 将C3D道路导入.brf文件 |
| 表XLS | `shiw-export-Tablexls` | 导出C3D内嵌表格为Excel |
| 图XLS | `shiw-export-CADxls` | 导出CAD图形元素为Excel |
| 全景 | `shiw-export-CAD2GBI` | 导出CAD元素为CSV，可导入全景平台 |
| DXF | `_AecExportToAutoCAD2010Dxf` | 导出DXF 2010文件 |

## 项目架构

```
shiw_C3D/
├── commands.cs                  # 主命令入口，实现 IExtensionApplication 接口
├── shiwRibbon.cs                # Ribbon 界面定义，创建选项卡和面板
├── Settings.cs                  # 用户配置管理
├── Handler/                     # 业务逻辑层
│   ├── adskCommandHandler.cs    # Ribbon 按钮命令路由
│   ├── commandHandler.cs        # 通用对象操作与排序算法
│   ├── cadHandler.cs            # CAD 图层/实体操作
│   ├── geomHandler.cs           # 几何算法（质心、多边形内部判断等）
│   ├── IOHandler.cs             # 文件 I/O（Excel/CSV/DXF 读写）
│   └── modelHandler.cs          # 数据模型定义
├── WPF/                         # UI 对话框（WinForms 风格）
│   ├── shiw_gen_3Ddrege.cs      # 三维超挖计算界面
│   ├── shiw_gen_thalweg1.cs     # 深泓线生成界面
│   ├── shiw_gen_spLines.cs      # 采样线生成界面
│   ├── shiw_export_Alignment.cs # 路线导出界面
│   ├── shiw_export_BIMsection.cs# BIM切片导出界面
│   ├── shiw_gen_install_frame.cs# 断面分装界面
│   ├── shiw_gen_shiwframe.cs    # 批装图框界面
│   └── ...                      # 其他功能对话框
├── Properties/                  # 程序集信息与资源
├── Resources/                   # 图标与图片资源
├── 3rdParty/                    # 第三方依赖库
│   ├── Autodesk/                # AutoCAD/Civil3D/Revit API DLL
│   ├── NPOI/                    # Excel 操作库
│   ├── netDxf/                  # DXF 读写库
│   ├── zip/                     # 压缩库 (Ionic.Zip)
│   └── shiwBIM/                 # shiwBIM 内部组件
└── packages/                    # NuGet 包
    ├── GeoAPI.Core              # 坐标系API
    ├── GeoAPI.CoordinateSystems # 坐标系定义
    ├── ProjNET4GeoAPI           # 坐标投影转换
    ├── Newtonsoft.Json          # JSON 序列化
    └── MathNet.Numerics         # 数值计算库
```

### 核心设计

- **命令层** (`commands.cs`)：通过 `[CommandMethod]` 特性注册 AutoCAD 命令，每个命令执行授权校验后调用业务逻辑
- **界面层** (`shiwRibbon.cs` + `WPF/`)：Ribbon 面板提供快捷入口，复杂功能通过 WinForms 对话框交互
- **逻辑层** (`Handler/`)：按职责分离为 CAD 操作、几何算法、文件 I/O、数据模型四大模块
- **授权模块** (`SHIWAuthorization`)：独立的授权验证系统，支持登录状态管理与使用日志

## 技术栈

| 技术 | 版本 | 用途 |
|------|------|------|
| C# | - | 主开发语言 |
| .NET Framework | 4.7.2 | 运行时框架 |
| AutoCAD Civil3D API | 2016 | 宿主平台 API |
| WPF / WinForms | - | 用户界面 |
| NPOI | 2.3.0 | Excel 读写 |
| netDxf | 2.0.3 | DXF 文件操作 |
| ProjNET4GeoAPI | 1.4.1 | 坐标系投影转换 |
| GeoAPI | 1.7.5 | 坐标系基础API |
| Newtonsoft.Json | 12.0.3 | JSON 序列化 |
| MathNet.Numerics | 4.9.0 | 数值计算 |
| Ionic.Zip | 1.9.1 | 压缩/解压 |

## 环境要求

- **操作系统**：Windows 7 及以上（64位）
- **宿主软件**：Autodesk AutoCAD Civil3D 2016
- **开发工具**：Visual Studio 2015 及以上
- **目标框架**：.NET Framework 4.7.2

## 编译与安装

### 编译

1. 克隆仓库：
   ```bash
   git clone https://github.com/0mao0/Civil3D-DredgeDesignPlugin.git
   ```

2. 使用 Visual Studio 打开 `shiw_C3D.sln`

3. 还原 NuGet 包（Visual Studio 会自动提示）

4. 确保本地已安装 Civil3D 2016，或确认 `3rdParty/Autodesk/` 下的引用 DLL 存在

5. 编译项目，输出程序集为 `shiwBIM-c3d.dll`

### 安装

将编译产物部署到 Civil3D 的 ApplicationPlugins 目录：

```
%APPDATA%\Autodesk\ApplicationPlugins\shiwBIM-c3d.bundle\Contents\R20\
```

启动 Civil3D 后，插件将自动加载并在 Ribbon 中创建 **"shiwBIM工具集"** 选项卡。

也可通过命令行手动加载：
```
NETLOAD shiwBIM-c3d.dll
```

## 使用教程

在线视频教程（Bilibili）：

- [shiwBIM基础教程 - Civil3D](https://www.bilibili.com/video/av78727216)
- [shiwBIM工具集 - Civil3D - 01高程点处理](https://www.bilibili.com/video/av78721552)
- [shiwBIM工具集 - Civil3D - 02曲面](https://www.bilibili.com/video/av78727426)
- [shiwBIM工具集 - Civil3D - 03轴线纵断面](https://www.bilibili.com/video/av78727662)
- [shiwBIM工具集 - Civil3D - 04横断面](https://www.bilibili.com/video/av78727778)
- [shiwBIM工具集 - Civil3D - 04横断面 - 疏浚](https://www.bilibili.com/video/av78728022)
- [shiwBIM工具集 - Civil3D - 05工程量](https://www.bilibili.com/video/av78728136)

## 典型工作流

### 疏浚设计流程

```
测量数据 → 高程点处理 → 创建曲面 → 路线设计 → 纵断面设计
    → 横断面采样 → 疏浚BIM设计 → 工程量计算 → 施工进度管理
```

1. **数据准备**：使用「万点归一」「Z值归位」等工具处理原始测量数据
2. **曲面建模**：创建TIN曲面，利用「平均滩面」「包络面」等进行分析
3. **设计建模**：创建路线、纵断面、装配，生成道路模型
4. **断面出图**：自动生成采样线与横断面图，批量调整图高、分装图框
5. **工程量提取**：生成材质列表，计算开挖/超挖量
6. **进度管理**：按施工进度生成采样线编组与BRIEF切片

## 许可证

本项目基于 [Apache License 2.0](LICENSE) 开源。

## 致谢

- 感谢所有参与测试和反馈的疏浚工程领域从业者
- 感谢 [NPOI](https://github.com/nissl-lab/npoi)、[netDxf](https://github.com/haplokuon/netDxf) 等优秀开源项目
