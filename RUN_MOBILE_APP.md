# 运行 MyPlan 移动应用指南

## 当前状态

✅ **后端 API**: 正在运行 (http://localhost:5247)
✅ **API 地址配置**: 已配置为 Android 模拟器地址 (10.0.2.2:5247)
❌ **MAUI 工作负载**: 需要安装

## 安装 MAUI 工作负载

### 方法 1: 使用 Visual Studio Installer（推荐）

这是最简单可靠的方法：

1. 打开 **Visual Studio Installer**
2. 点击"修改"
3. 在"工作负载"选项卡中，勾选：
   - ✅ **.NET Multi-platform App UI 开发**
4. 点击"修改"开始安装
5. 等待安装完成（可能需要 10-30 分钟）

### 方法 2: 使用命令行

如果网络环境良好，可以使用命令行：

```bash
# 安装 MAUI 工作负载
dotnet workload install maui

# 或者使用项目还原
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet workload restore
```

**注意**: 如果遇到网络错误或证书错误，请使用方法 1。

### 方法 3: 配置代理（如果有网络问题）

如果命令行安装失败，可以配置代理：

```bash
# 设置代理
set HTTP_PROXY=http://your-proxy:port
set HTTPS_PROXY=http://your-proxy:port

# 然后再安装
dotnet workload install maui
```

## 安装完成后运行应用

### 1. 使用 Visual Studio（推荐）

1. 打开 `D:\T8\MyPlan\MyPlan.Mobile\MyPlan.Mobile.csproj`
2. 在工具栏选择目标平台：
   - **Android Emulator** (Android 模拟器)
   - **Android Device** (真机)
3. 点击"运行"按钮或按 F5

### 2. 使用命令行

#### 运行 Android 应用

```bash
cd D:\T8\MyPlan\MyPlan.Mobile

# 构建项目
dotnet build -f net9.0-android

# 运行到模拟器
dotnet build -t:Run -f net9.0-android
```

#### 运行 iOS 应用（仅 macOS）

```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet build -t:Run -f net9.0-ios
```

## 使用真机测试

如果要在真机上测试，需要修改 API 地址：

### 1. 获取电脑 IP 地址

```bash
# Windows
ipconfig

# 查找 "IPv4 地址"，例如: 192.168.1.100
```

### 2. 修改 API 地址

编辑 `MyPlan.Mobile/Services/PlanApiService.cs`:

```csharp
// 将 10.0.2.2 替换为你的电脑 IP
private const string BaseUrl = "http://192.168.1.100:5247";
```

### 3. 确保防火墙允许连接

```bash
# Windows 防火墙添加规则
netsh advfirewall firewall add rule name="MyPlan API" dir=in action=allow protocol=TCP localport=5247
```

### 4. 启用 USB 调试（Android）

1. 在手机上进入"设置" > "关于手机"
2. 连续点击"版本号" 7 次，启用开发者选项
3. 进入"开发者选项"，启用"USB 调试"
4. 用 USB 线连接手机到电脑
5. 在手机上允许 USB 调试

## 验证安装

安装完成后，运行以下命令验证：

```bash
# 检查 MAUI 工作负载
dotnet workload list

# 应该看到类似输出：
# maui-android    9.0.x/9.0.100
# maui-ios        9.0.x/9.0.100
```

## 故障排查

### 问题 1: 工作负载安装失败

**错误**: SSL connection could not be established / 证书错误

**解决方案**:
- 使用 Visual Studio Installer 安装（推荐）
- 检查网络连接
- 配置代理
- 重启电脑后重试

### 问题 2: 模拟器无法连接到 API

**错误**: 应用显示"无法连接到服务器"

**检查清单**:
1. ✅ API 是否正在运行？访问 http://localhost:5247
2. ✅ API 地址是否配置为 `http://10.0.2.2:5247`？
3. ✅ 模拟器是否正常启动？

### 问题 3: 真机无法连接到 API

**检查清单**:
1. ✅ 手机和电脑在同一 WiFi 网络？
2. ✅ API 地址配置为电脑的实际 IP？
3. ✅ 防火墙是否允许 5247 端口？
4. ✅ 在手机浏览器访问 http://电脑IP:5247 是否能看到 API？

### 问题 4: Android SDK 未找到

**解决方案**:
- 使用 Visual Studio Installer 安装 Android SDK
- 或手动下载 Android Studio 并配置 ANDROID_HOME 环境变量

## 快速测试流程

安装完成后，按以下步骤测试：

1. **确认 API 运行**
   ```bash
   curl http://localhost:5247/api/plans
   ```

2. **构建移动应用**
   ```bash
   cd D:\T8\MyPlan\MyPlan.Mobile
   dotnet build -f net9.0-android
   ```

3. **启动模拟器并运行**
   ```bash
   dotnet build -t:Run -f net9.0-android
   ```

4. **在应用中测试**
   - 下拉刷新查看现有计划
   - 创建新计划
   - 标记计划为完成
   - 删除计划

## 预期效果

应用启动后，你应该看到：

1. **主界面**
   - 顶部：添加新计划的表单
   - 下方：计划列表（显示之前通过 API 创建的计划）

2. **功能测试**
   - ✅ 下拉刷新加载计划
   - ✅ 创建新计划
   - ✅ 点击复选框切换完成状态
   - ✅ 左滑删除计划

## 需要帮助？

如果遇到问题：

1. 查看 API 日志（运行 API 的终端窗口）
2. 查看应用日志（Visual Studio 输出窗口）
3. 确认网络连接
4. 检查配置文件

---

**当前项目状态**:
- ✅ API 后端：完全正常
- ✅ 数据库：已创建并测试
- ✅ 移动应用代码：已完成
- ⏳ MAUI 工作负载：需要安装

**下一步**: 安装 MAUI 工作负载，然后运行应用！
