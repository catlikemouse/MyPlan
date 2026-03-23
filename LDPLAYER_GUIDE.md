# 雷电模拟器安装 MyPlan 指南

## ✅ 雷电模拟器兼容性

雷电模拟器完全支持安装和运行 MyPlan 应用！

---

## 📥 安装步骤

### 方法 1：拖拽安装（最简单）

1. **打开雷电模拟器**

2. **直接拖拽 APK**
   - 找到 `D:\T8\MyPlan\MyPlan-v1.0.apk`
   - 直接拖拽到雷电模拟器窗口
   - 等待自动安装（约 10-30 秒）

3. **完成**
   - 安装完成后会在桌面看到 MyPlan 图标

### 方法 2：通过雷电模拟器的 APK 安装器

1. **打开雷电模拟器**

2. **点击右侧工具栏的"APK"图标**
   - 或点击"共享文件夹"图标

3. **选择 APK 文件**
   - 浏览到 `D:\T8\MyPlan\MyPlan-v1.0.apk`
   - 点击打开

4. **等待安装完成**

### 方法 3：通过 ADB 安装

```bash
# 雷电模拟器的 ADB 端口通常是 5555 或 5554
adb connect 127.0.0.1:5555
adb install D:\T8\MyPlan\MyPlan-v1.0.apk
```

---

## ⚙️ 配置 API 连接

### 重要：雷电模拟器的网络配置

雷电模拟器与 Android SDK 模拟器不同，需要使用不同的地址。

#### 选项 1：使用 localhost（推荐）

雷电模拟器可以直接访问主机的 localhost：

1. **修改 API 地址**

编辑 `MyPlan.Mobile/Services/PlanApiService.cs`：

```csharp
// 雷电模拟器使用
private const string BaseUrl = "http://localhost:5247";
// 或
private const string BaseUrl = "http://127.0.0.1:5247";
```

2. **重新生成 APK**

```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk
cp bin/Release/net9.0-android/com.myplan.mobile-Signed.apk D:\T8\MyPlan\MyPlan-v1.0-LDPlayer.apk
```

#### 选项 2：使用电脑 IP

如果 localhost 不工作，使用电脑的实际 IP：

1. **获取电脑 IP**
```bash
ipconfig
```
查找 "IPv4 地址"，例如：192.168.1.100

2. **修改 API 地址**
```csharp
private const string BaseUrl = "http://192.168.1.100:5247";
```

3. **重新生成 APK**

---

## 🚀 启动和测试

### 1. 确保 API 正在运行

```bash
# 检查 API 状态
curl http://localhost:5247/api/plans

# 如果未运行，启动 API
cd D:\T8\MyPlan\MyPlan.Api
dotnet run
```

### 2. 在雷电模拟器中打开应用

- 点击桌面上的 MyPlan 图标
- 首次启动可能需要几秒钟

### 3. 测试功能

1. **下拉刷新**
   - 应该看到 2 个现有计划

2. **创建新计划**
   - 输入标题和内容
   - 点击"创建计划"

3. **标记完成**
   - 点击复选框

4. **删除计划**
   - 左滑删除

---

## 🔧 雷电模拟器设置优化

### 推荐配置

1. **打开雷电模拟器设置**
   - 点击右上角的设置图标

2. **性能设置**
   - CPU: 2-4 核
   - 内存: 2048-4096 MB
   - 分辨率: 1280x720 或 1920x1080

3. **网络设置**
   - 网络模式: 桥接模式（如果 localhost 不工作）

### 启用 Root（可选）

如果需要调试：
1. 设置 > 其他设置
2. 启用 Root 权限

---

## 🐛 故障排查

### 问题 1：无法连接到服务器

**症状**：应用显示空列表

**解决方案**：

1. **测试网络连接**
   - 在雷电模拟器中打开浏览器
   - 访问 `http://localhost:5247`
   - 应该看到 Swagger UI

2. **如果无法访问**
   - 尝试使用电脑 IP 代替 localhost
   - 检查防火墙设置

3. **检查 API 是否运行**
   ```bash
   curl http://localhost:5247/api/plans
   ```

### 问题 2：安装失败

**症状**：拖拽 APK 后无反应

**解决方案**：
1. 确保雷电模拟器已完全启动
2. 尝试重启雷电模拟器
3. 使用 APK 安装器方法

### 问题 3：应用闪退

**症状**：打开应用立即关闭

**解决方案**：
1. 检查雷电模拟器的 Android 版本（推荐 Android 7 或更高）
2. 增加模拟器内存到 4GB
3. 重新安装应用

### 问题 4：网络请求超时

**症状**：加载很慢或超时

**解决方案**：
1. 检查 API 响应速度：`curl http://localhost:5247/api/plans`
2. 尝试使用 127.0.0.1 代替 localhost
3. 检查防火墙是否阻止连接

---

## 📊 雷电模拟器 vs Android SDK 模拟器

| 特性 | 雷电模拟器 | Android SDK 模拟器 |
|------|-----------|-------------------|
| 安装难度 | ⭐ 简单 | ⭐⭐⭐ 复杂 |
| 性能 | ⭐⭐⭐⭐ 好 | ⭐⭐⭐ 一般 |
| localhost 访问 | ✅ 支持 | ❌ 需要 10.0.2.2 |
| 拖拽安装 | ✅ 支持 | ❌ 不支持 |
| 游戏性能 | ⭐⭐⭐⭐⭐ 优秀 | ⭐⭐ 较差 |
| 开发调试 | ⭐⭐⭐ 一般 | ⭐⭐⭐⭐⭐ 优秀 |

---

## 🎮 雷电模拟器特有功能

### 1. 多开功能
- 可以同时运行多个实例测试

### 2. 键盘映射
- 可以设置键盘快捷键

### 3. 共享文件夹
- 方便在电脑和模拟器间传输文件

### 4. 截图录屏
- 内置截图和录屏功能

---

## 📝 快速命令

### 生成雷电模拟器专用 APK

```bash
# 1. 修改 API 地址为 localhost
# 编辑 MyPlan.Mobile/Services/PlanApiService.cs
# private const string BaseUrl = "http://localhost:5247";

# 2. 构建 APK
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk

# 3. 复制到项目根目录
cp bin/Release/net9.0-android/com.myplan.mobile-Signed.apk D:\T8\MyPlan\MyPlan-v1.0-LDPlayer.apk
```

### 通过 ADB 连接雷电模拟器

```bash
# 查找雷电模拟器端口
adb devices

# 连接（通常是 5555）
adb connect 127.0.0.1:5555

# 安装 APK
adb install D:\T8\MyPlan\MyPlan-v1.0.apk

# 查看日志
adb logcat | grep MyPlan
```

---

## ✅ 推荐使用流程

### 第一次使用

1. ✅ 确保 API 正在运行
2. ✅ 打开雷电模拟器
3. ✅ 拖拽 APK 安装
4. ✅ 打开应用测试

### 如果当前 APK 无法连接

1. ✅ 修改 API 地址为 `localhost:5247`
2. ✅ 重新生成 APK
3. ✅ 卸载旧版本
4. ✅ 安装新版本

---

## 🎯 测试清单

安装后测试以下功能：

- [ ] 应用启动成功
- [ ] 下拉刷新显示现有计划
- [ ] 创建新计划
- [ ] 标记计划为完成
- [ ] 取消完成状态
- [ ] 左滑删除计划
- [ ] 网络连接正常

---

## 💡 提示

1. **雷电模拟器通常可以直接访问 localhost**，比 Android SDK 模拟器更方便

2. **当前 APK 配置为 10.0.2.2:5247**（Android SDK 模拟器地址），在雷电模拟器中可能无法连接

3. **建议重新生成一个使用 localhost 的版本**，专门用于雷电模拟器

4. **如果遇到网络问题**，可以在雷电模拟器的浏览器中访问 `http://localhost:5247` 测试连接

---

**当前 APK**: `D:\T8\MyPlan\MyPlan-v1.0.apk`（配置为 Android SDK 模拟器）

**需要生成雷电模拟器专用版本吗？** 我可以帮你修改 API 地址并重新构建。
