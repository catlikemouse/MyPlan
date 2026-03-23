# MyPlan Mobile App

基于 .NET MAUI 的跨平台移动应用，用于管理个人计划。

## 功能特性

- 查看所有计划列表
- 创建新计划
- 标记计划为已完成/未完成
- 删除计划
- 下拉刷新
- 滑动删除

## 技术栈

- .NET 9.0
- .NET MAUI
- MVVM 架构
- CommunityToolkit.Mvvm
- HttpClient (REST API)

## 配置

### 修改 API 服务器地址

编辑 `Services/PlanApiService.cs` 文件，修改 `BaseUrl` 常量：

```csharp
private const string BaseUrl = "http://your-server-ip:5000";
```

将 `your-server-ip` 替换为实际的服务器 IP 地址或域名。

### Android 网络权限

应用已配置网络权限，可以访问互联网。详见 `Platforms/Android/AndroidManifest.xml`。

## 构建和运行

### 前置要求

- Visual Studio 2022 或 Visual Studio Code
- .NET 9.0 SDK
- .NET MAUI 工作负载

### 安装 MAUI 工作负载

```bash
dotnet workload install maui
```

### 构建项目

```bash
cd MyPlan.Mobile
dotnet build
```

### 运行 Android 应用

```bash
dotnet build -t:Run -f net9.0-android
```

### 运行 iOS 应用

```bash
dotnet build -t:Run -f net9.0-ios
```

## 项目结构

```
MyPlan.Mobile/
├── Models/              # 数据模型
│   └── PlanItem.cs
├── Services/            # API 服务
│   └── PlanApiService.cs
├── ViewModels/          # 视图模型
│   └── MainViewModel.cs
├── Views/               # 视图
│   ├── MainPage.xaml
│   └── MainPage.xaml.cs
├── Converters/          # 值转换器
│   └── CompletedToTextDecorationConverter.cs
├── Platforms/           # 平台特定代码
│   ├── Android/
│   └── iOS/
├── App.xaml             # 应用资源
├── App.xaml.cs
└── MauiProgram.cs       # 应用入口
```

## 注意事项

### Android 开发

1. 确保已安装 Android SDK
2. 如果使用模拟器，服务器地址使用 `10.0.2.2` 代替 `localhost`
3. 如果使用真机，确保手机和服务器在同一网络

### iOS 开发

1. 需要 macOS 系统和 Xcode
2. 需要配置开发者证书
3. 如果访问 HTTP 服务器，需要在 `Info.plist` 中配置 App Transport Security

## 故障排查

### 无法连接到服务器

1. 检查服务器是否正常运行
2. 检查防火墙设置
3. 确认 API 地址配置正确
4. Android 模拟器使用 `10.0.2.2` 而不是 `localhost`

### 构建失败

1. 确保已安装 .NET MAUI 工作负载
2. 清理并重新构建：`dotnet clean && dotnet build`
3. 检查 NuGet 包是否正确还原
