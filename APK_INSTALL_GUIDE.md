# MyPlan APK 安装指南

## 📱 APK 文件信息

- **文件名**: MyPlan-v1.0.apk
- **位置**: `D:\T8\MyPlan\MyPlan-v1.0.apk`
- **大小**: 58 MB
- **版本**: 1.0
- **包名**: com.myplan.mobile
- **最低 Android 版本**: Android 5.0 (API 21)

---

## 📥 安装步骤

### 方法 1：通过 USB 传输（推荐）

1. **连接手机到电脑**
   - 使用 USB 数据线连接

2. **传输 APK 文件**
   - 将 `D:\T8\MyPlan\MyPlan-v1.0.apk` 复制到手机存储
   - 可以放在 `Download` 或任何文件夹

3. **在手机上安装**
   - 打开文件管理器
   - 找到 `MyPlan-v1.0.apk`
   - 点击安装
   - 如果提示"未知来源"，需要允许安装

### 方法 2：通过 ADB 安装

```bash
# 确保手机已连接并启用 USB 调试
"C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" install D:\T8\MyPlan\MyPlan-v1.0.apk
```

### 方法 3：通过云盘/邮件

1. 上传 APK 到云盘（百度网盘、OneDrive 等）
2. 在手机上下载
3. 点击安装

---

## ⚙️ 首次使用配置

### 重要：配置 API 地址

由于你使用的是真机，需要修改 API 地址为电脑的实际 IP。

#### 1. 获取电脑 IP 地址

在电脑上运行：
```bash
ipconfig
```

查找 "IPv4 地址"，例如：`192.168.1.100`

#### 2. 修改代码并重新构建

编辑 `MyPlan.Mobile/Services/PlanApiService.cs`：

```csharp
// 当前配置（仅适用于模拟器）
private const string BaseUrl = "http://10.0.2.2:5247";

// 改为你的电脑 IP（真机使用）
private const string BaseUrl = "http://192.168.1.100:5247";
```

#### 3. 重新生成 APK

```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk
cp bin/Release/net9.0-android/com.myplan.mobile-Signed.apk D:\T8\MyPlan\MyPlan-v1.0-RealDevice.apk
```

#### 4. 配置防火墙

确保电脑防火墙允许 5247 端口：

```bash
netsh advfirewall firewall add rule name="MyPlan API" dir=in action=allow protocol=TCP localport=5247
```

---

## 🔧 允许安装未知来源应用

### Android 8.0 及以上

1. 打开 **设置**
2. 进入 **安全** 或 **应用和通知**
3. 找到 **安装未知应用**
4. 选择你用来安装的应用（如文件管理器）
5. 允许 **允许来自此来源**

### Android 7.0 及以下

1. 打开 **设置**
2. 进入 **安全**
3. 启用 **未知来源**

---

## 🚀 启动应用

### 1. 确保 API 正在运行

在电脑上：
```bash
# 检查 API 状态
curl http://localhost:5247/api/plans

# 如果未运行，启动 API
cd D:\T8\MyPlan\MyPlan.Api
dotnet run
```

### 2. 确保手机和电脑在同一网络

- 连接到相同的 WiFi
- 或使用 USB 网络共享

### 3. 打开应用

- 点击 MyPlan 图标
- 首次启动可能需要几秒钟

---

## 📋 功能测试

### 测试清单

1. **下拉刷新**
   - 应该看到 2 个现有计划
   - "Build REST API"
   - "Learn .NET MAUI - Updated"

2. **创建新计划**
   - 输入标题和内容
   - 点击"创建计划"
   - 应该显示成功消息

3. **标记完成**
   - 点击计划右侧的复选框
   - 标题应该显示删除线

4. **删除计划**
   - 左滑计划项
   - 点击"删除"
   - 确认删除

---

## 🐛 故障排查

### 问题 1：无法连接到服务器

**症状**：应用显示空列表或加载失败

**解决方案**：
1. 检查 API 是否运行：`curl http://localhost:5247/api/plans`
2. 检查手机和电脑是否在同一网络
3. 检查 API 地址配置是否正确
4. 在手机浏览器访问 `http://你的电脑IP:5247` 测试连接

### 问题 2：安装失败

**症状**：点击 APK 无法安装

**解决方案**：
1. 确保已允许安装未知来源应用
2. 检查存储空间是否足够（需要约 150MB）
3. 尝试重启手机后再安装

### 问题 3：应用闪退

**症状**：打开应用立即关闭

**解决方案**：
1. 检查 Android 版本是否 >= 5.0
2. 清除应用数据后重试
3. 卸载后重新安装

### 问题 4：网络权限被拒绝

**症状**：无法访问网络

**解决方案**：
1. 打开 **设置** > **应用** > **MyPlan**
2. 进入 **权限**
3. 确保允许 **网络访问**

---

## 📊 性能说明

### APK 大小说明

- **当前大小**: 58 MB
- **原因**: 禁用了代码裁剪以避免内存不足错误
- **包含**: 完整的 .NET 运行时和所有依赖

### 内存优化

由于构建时内存限制，我们采用了以下优化：
- ✅ 禁用代码裁剪 (PublishTrimmed=false)
- ✅ 禁用 AOT 编译 (RunAOTCompilation=false)
- ✅ 禁用链接优化 (AndroidLinkMode=None)

这会导致 APK 较大，但确保了兼容性和稳定性。

---

## 🔄 更新应用

如果需要更新：

1. 修改代码
2. 增加版本号（在 `MyPlan.Mobile.csproj` 中）
3. 重新构建 APK
4. 卸载旧版本
5. 安装新版本

---

## 📱 系统要求

- **最低版本**: Android 5.0 (API 21)
- **推荐版本**: Android 8.0 或更高
- **存储空间**: 至少 150 MB
- **网络**: WiFi 或移动数据
- **权限**: 网络访问

---

## 📞 技术支持

如果遇到问题：

1. 查看 API 日志（运行 API 的终端）
2. 检查网络连接
3. 确认配置正确
4. 查看项目文档：`D:\T8\MyPlan\README.md`

---

**APK 位置**: `D:\T8\MyPlan\MyPlan-v1.0.apk`

**注意**: 当前 APK 配置为模拟器地址 (10.0.2.2:5247)，真机使用需要重新构建！
