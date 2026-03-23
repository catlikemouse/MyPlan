# MyPlan - 个人计划管理系统

一个完整的跨平台计划管理解决方案，包含 RESTful API 后端和 .NET MAUI 移动客户端。

## 项目结构

```
MyPlan/
├── MyPlan.Api/          # ASP.NET Core Web API 后端
├── MyPlan.Mobile/       # .NET MAUI 移动客户端
└── deployment/          # Linux 部署配置
```

## 功能特性

### 后端 API (MyPlan.Api)

- ✅ RESTful API 设计
- ✅ SQLite 数据库
- ✅ 依赖注入架构
- ✅ FluentValidation 数据验证
- ✅ 全局异常处理
- ✅ CORS 支持
- ✅ Swagger/OpenAPI 文档
- ✅ 异步操作
- ✅ Linux 部署支持

### 移动客户端 (MyPlan.Mobile)

- ✅ 跨平台支持 (Android/iOS)
- ✅ MVVM 架构
- ✅ 下拉刷新
- ✅ 滑动删除
- ✅ 实时数据同步
- ✅ 友好的用户界面

## 快速开始

### 1. 启动后端 API

```bash
cd MyPlan.Api
dotnet run
```

API 将在 http://localhost:5000 启动。

访问 Swagger UI: http://localhost:5000 (开发环境)

### 2. 配置移动客户端

编辑 `MyPlan.Mobile/Services/PlanApiService.cs`，设置服务器地址：

```csharp
private const string BaseUrl = "http://your-server-ip:5000";
```

### 3. 运行移动应用

```bash
cd MyPlan.Mobile
dotnet build -t:Run -f net9.0-android
```

## API 端点

| 方法 | 端点 | 描述 |
|------|------|------|
| GET | `/api/plans` | 获取所有计划 |
| GET | `/api/plans/{id}` | 获取指定计划 |
| POST | `/api/plans` | 创建新计划 |
| PUT | `/api/plans/{id}` | 更新计划 |
| DELETE | `/api/plans/{id}` | 删除计划 |
| PUT | `/api/plans/{id}/toggle` | 切换完成状态 |

## 数据模型

```csharp
public class PlanItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string CreatedAt { get; set; }
    public bool IsCompleted { get; set; }
    public string AiFeedback { get; set; }
}
```

## 部署到 Linux

详细部署说明请参考 [deployment/README.md](deployment/README.md)

快速部署：

```bash
cd MyPlan
sudo chmod +x deployment/deploy.sh
sudo ./deployment/deploy.sh
```

## 技术栈

### 后端
- .NET 9.0
- ASP.NET Core Minimal API
- SQLite + Dapper
- FluentValidation
- Swashbuckle (Swagger)

### 移动端
- .NET MAUI
- CommunityToolkit.Mvvm
- XAML

## 开发环境要求

- .NET 9.0 SDK
- Visual Studio 2022 或 VS Code
- .NET MAUI 工作负载 (移动开发)
- Android SDK (Android 开发)
- Xcode (iOS 开发，仅 macOS)

## 优化亮点

1. **架构优化**
   - 依赖注入模式
   - 服务层分离
   - MVVM 架构

2. **性能优化**
   - 异步操作
   - 连接池管理
   - 高效的数据访问

3. **安全性**
   - 输入验证
   - 全局异常处理
   - CORS 配置

4. **可维护性**
   - 清晰的项目结构
   - 代码复用
   - 完善的文档

5. **部署友好**
   - systemd 服务配置
   - Nginx 反向代理
   - 自动化部署脚本

## 许可证

MIT License

## 贡献

欢迎提交 Issue 和 Pull Request！
