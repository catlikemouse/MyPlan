# MyPlan 项目启动指南

## 快速启动

### 1. 启动后端 API

```bash
cd /d/T8/MyPlan/MyPlan.Api
dotnet run
```

API 将启动在：`http://localhost:5247`

**Swagger 文档地址**：http://localhost:5247

### 2. 测试 API

#### 使用浏览器
直接访问 http://localhost:5247 查看 Swagger UI，可以在线测试所有 API。

#### 使用 curl 测试

**健康检查：**
```bash
curl http://localhost:5247/
```

**获取所有计划：**
```bash
curl http://localhost:5247/api/plans
```

**创建新计划：**
```bash
curl -X POST http://localhost:5247/api/plans \
  -H "Content-Type: application/json" \
  -d "{\"title\":\"测试计划\",\"content\":\"这是一个测试计划\"}"
```

**更新计划：**
```bash
curl -X PUT http://localhost:5247/api/plans/1 \
  -H "Content-Type: application/json" \
  -d "{\"title\":\"更新的计划\",\"content\":\"更新后的内容\"}"
```

**切换完成状态：**
```bash
curl -X PUT http://localhost:5247/api/plans/1/toggle
```

**删除计划：**
```bash
curl -X DELETE http://localhost:5247/api/plans/1
```

### 3. 配置移动客户端

在运行移动应用之前，需要配置 API 服务器地址。

编辑文件：`MyPlan.Mobile/Services/PlanApiService.cs`

```csharp
// 本地开发（使用真机）
private const string BaseUrl = "http://你的电脑IP:5247";

// 本地开发（使用 Android 模拟器）
private const string BaseUrl = "http://10.0.2.2:5247";

// 生产环境
private const string BaseUrl = "http://your-server-domain.com";
```

**获取你的电脑 IP 地址：**

Windows:
```bash
ipconfig
```
查找 "IPv4 地址"

Linux/Mac:
```bash
ifconfig
```

### 4. 运行移动应用

#### 前置要求
- 已安装 .NET MAUI 工作负载
- Android SDK（Android 开发）
- Xcode（iOS 开发，仅 macOS）

#### 安装 MAUI 工作负载（如果还没安装）
```bash
dotnet workload install maui
```

#### 运行 Android 应用

**使用模拟器：**
```bash
cd /d/T8/MyPlan/MyPlan.Mobile
dotnet build -t:Run -f net9.0-android
```

**使用真机：**
1. 启用 USB 调试
2. 连接手机到电脑
3. 运行上述命令

#### 运行 iOS 应用（仅 macOS）
```bash
cd /d/T8/MyPlan/MyPlan.Mobile
dotnet build -t:Run -f net9.0-ios
```

### 5. 使用 Visual Studio

#### 启动 API
1. 打开 `MyPlan.Api/MyPlan.Api.csproj`
2. 按 F5 或点击"运行"按钮

#### 运行移动应用
1. 打开 `MyPlan.Mobile/MyPlan.Mobile.csproj`
2. 选择目标平台（Android/iOS）
3. 选择设备或模拟器
4. 按 F5 或点击"运行"按钮

## 常见问题

### API 端口冲突
如果 5247 端口被占用，可以修改端口：

编辑 `MyPlan.Api/Properties/launchSettings.json`：
```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:你的端口号"
    }
  }
}
```

### 移动应用无法连接到 API

**检查清单：**
1. ✅ API 是否正在运行？
2. ✅ 防火墙是否允许该端口？
3. ✅ 手机和电脑是否在同一网络？
4. ✅ API 地址配置是否正确？
5. ✅ Android 模拟器使用 `10.0.2.2` 而不是 `localhost`

**Windows 防火墙设置：**
```bash
# 允许端口 5247
netsh advfirewall firewall add rule name="MyPlan API" dir=in action=allow protocol=TCP localport=5247
```

### MAUI 工作负载安装失败

如果网络问题导致安装失败，可以：
1. 使用 VPN
2. 配置 NuGet 镜像源
3. 使用 Visual Studio Installer 安装 MAUI 工作负载

### 数据库位置

SQLite 数据库文件位于：
```
D:\T8\MyPlan\MyPlan.Api\myplan.db
```

可以使用 SQLite 工具（如 DB Browser for SQLite）查看数据。

## 停止服务

### 停止 API
在运行 API 的终端按 `Ctrl+C`

### 停止移动应用
在设备上关闭应用

## 开发模式 vs 生产模式

### 开发模式（默认）
- Swagger UI 可用
- 详细的错误信息
- 热重载支持

### 生产模式
```bash
dotnet run --environment Production
```
- Swagger UI 禁用
- 简化的错误信息
- 性能优化

## 下一步

- 📖 查看 [API 文档](http://localhost:5247)
- 🚀 [部署到 Linux](deployment/README.md)
- 📱 自定义移动应用界面
- 🔧 添加更多功能

## 技术支持

遇到问题？检查：
1. 项目根目录的 README.md
2. deployment/README.md（部署相关）
3. MyPlan.Mobile/README.md（移动端相关）
