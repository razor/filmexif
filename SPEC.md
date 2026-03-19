# FilmEXIF - 胶片扫描EXIF信息管理工具

## 1. 项目概述

**项目名称**: FilmEXIF
**项目类型**: Windows桌面应用程序
**核心功能**: 为扫描胶片图片批量添加EXIF元数据信息
**目标用户**: 胶片摄影师、胶片扫描工作室

## 2. 技术栈

- **框架**: .NET 9 + WPF
- **编程语言**: C# 12
- **EXIF处理**: MetadataExtractor (读取) + WPF BitmapMetadata (写入)
- **数据存储**: YAML文件本地存储 (人类可读)
- **UI**: 原生WPF，现代化设计风格

## 3. 功能列表

### 3.1 数据管理模块
- [x] 扫描仪管理 (CRUD) - 品牌、型号
- [x] 相机管理 (CRUD) - 品牌、型号
- [x] 镜头管理 (CRUD) - 品牌、型号
- [x] 胶卷管理 (CRUD) - 品牌、型号、ISO
- [x] 扫描软件管理 (CRUD) - 名称、版本

### 3.2 主界面功能
- [x] 文件夹拖放支持
- [x] 胶卷/相机/镜头/扫描仪/软件下拉选择
- [x] 启动时自动恢复上次选择
- [x] 开始扫描按钮
- [x] 超过41张图片时确认提示

### 3.3 EXIF写入功能
- [x] 支持格式: TIFF, JPEG (DNG需要第三方库支持)
- [x] 递归处理子目录: 否
- [x] EXIF字段映射:
  | 数据字段 | EXIF标签 |
  |---------|---------|
  | 胶卷启用日期 | DateTimeOriginal |
  | 胶卷扫描日期 | DateTimeDigitized |
  | 相机品牌/型号 | Make/Model |
  | 镜头品牌/型号 | LensMake/LensModel |
  | 胶卷ISO | ISO |
  | 扫描仪信息 | ImageDescription (ScannerBrand:XXX, ScannerModel:XXX) |
  | 拍摄完成日期 | ImageDescription (DateFilmFinished:XXX) |
  | 冲洗日期 | ImageDescription (DateProcessed:XXX) |
  | 胶卷品牌 | ImageDescription (FilmBrand:XXX) |
  | 胶卷型号 | ImageDescription (FilmModel:XXX) |

## 4. UI/UX 设计方向

### 4.1 整体风格
- 现代化WPF设计，使用MahApps.Metro或类似现代控件库
- 深色主题优先（适合摄影师工作环境）
- 简洁清晰的布局

### 4.2 导航结构
- 左侧导航栏 + 右侧内容区
- 主页面: 扫描工作区
- 子页面: 扫描仪管理、相机管理、镜头管理、胶卷管理、扫描软件管理

### 4.3 颜色方案
- 主色: 深灰色 (#2D2D30)
- 强调色: 琥珀色/橙色 (#FF8C00) - 胶片/复古感
- 文字: 白色/浅灰色

### 4.4 布局规划
```
┌─────────────────────────────────────────────────────────┐
│  FilmEXIF                                    [─][□][×]  │
├──────────┬──────────────────────────────────────────────┤
│          │  ┌─────────────────────────────────────────┐  │
│  主界面   │  │     拖放文件夹到此处或点击选择          │  │
│          │  └─────────────────────────────────────────┘  │
│  扫描仪   │                                              │
│  相机     │  已选择: C:\Photos\2024\Roll001              │
│  镜头     │  文件数量: 36                                │
│  胶卷     │                                              │
│  扫描软件 │  胶卷: [Kodak Portra 400    ▼]              │
│          │  相机: [Nikon F3            ▼]              │
│          │  镜头: [Nikkor 50mm f/1.4    ▼]              │
│          │  扫描仪: [Epson V600         ▼]              │
│          │  软件: [VueScan             ▼]               │
│          │                                              │
│          │  胶卷启用日期: [2024-03-15]                  │
│          │  拍摄完成日期: [2024-03-16]                  │
│          │  冲洗日期:     [2024-03-18]                  │
│          │  扫描日期:     [2024-03-19]                  │
│          │                                              │
│          │         [ 开始扫描 ]                         │
└──────────┴──────────────────────────────────────────────┘
```

## 5. 数据模型

### 5.1 Scanner (扫描仪)
```csharp
class Scanner {
    Guid Id;
    string Brand;
    string Model;
}
```

### 5.2 Camera (相机)
```csharp
class Camera {
    Guid Id;
    string Brand;
    string Model;
}
```

### 5.3 Lens (镜头)
```csharp
class Lens {
    Guid Id;
    string Brand;
    string Model;
}
```

### 5.4 FilmStock (胶卷)
```csharp
class FilmStock {
    Guid Id;
    string Brand;
    string Model;
    int ISO;
}
```

### 5.5 ScanningSoftware (扫描软件)
```csharp
class ScanningSoftware {
    Guid Id;
    string Name;
    string Version;
}
```

### 5.6 AppSettings (应用设置)
```csharp
class AppSettings {
    Guid? LastFilmId;
    Guid? LastCameraId;
    Guid? LastLensId;
    Guid? LastScannerId;
    Guid? LastSoftwareId;
}
```

## 6. 文件结构

```
FilmEXIF/
├── FilmEXIF.sln
├── SPEC.md
├── src/
│   └── FilmEXIF/
│       ├── FilmEXIF.csproj
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── MainWindow.xaml
│       ├── MainWindow.xaml.cs
│       ├── Models/
│       │   ├── Scanner.cs
│       │   ├── Camera.cs
│       │   ├── Lens.cs
│       │   ├── FilmStock.cs
│       │   ├── ScanningSoftware.cs
│       │   └── AppSettings.cs
│       ├── ViewModels/
│       │   ├── ViewModelBase.cs
│       │   ├── MainViewModel.cs
│       │   └── ManagementViewModel.cs
│       ├── Views/
│       │   ├── MainPage.xaml
│       │   ├── ScannerManagementPage.xaml
│       │   ├── CameraManagementPage.xaml
│       │   ├── LensManagementPage.xaml
│       │   ├── FilmStockManagementPage.xaml
│       │   └── SoftwareManagementPage.xaml
│       ├── Services/
│       │   ├── DataService.cs
│       │   └── ExifService.cs
│       └── Converters/
│           └── BoolToVisibilityConverter.cs
└── data/  (运行时创建于 %APPDATA%/FilmEXIF/，存储YAML数据)
```

## 7. 验收标准

- [x] 程序能够在Windows 10/11上正常运行
- [x] 支持TIFF、JPEG、DNG格式的EXIF读写
- [x] 5个管理页面CRUD功能完整
- [x] 拖放文件夹功能正常
- [x] 超过41张图片有确认提示
- [x] 设置能够持久化保存并自动恢复
