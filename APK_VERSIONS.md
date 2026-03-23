# MyPlan APK 版本说明

## 📱 可用版本

### 版本 1：雷电模拟器专用版（推荐）

- **文件名**: `MyPlan-v1.0-LDPlayer.apk`
- **位置**: `D:\T8\MyPlan\MyPlan-v1.0-LDPlayer.apk`
- **API 地址**: `http://localhost:5247`
- **适用于**:
  - ✅ 雷电模拟器
  - ✅ 夜神模拟器
  - ✅ MuMu 模拟器
  - ✅ 其他支持 localhost 的模拟器
- **大小**: 58 MB
- **生成时间**: 2026-03-20 09:52

### 版本 2：Android SDK 模拟器专用版

- **文件名**: `MyPlan-v1.0.apk`
- **位置**: `D:\T8\MyPlan\MyPlan-v1.0.apk`
- **API 地址**: `http://10.0.2.2:5247`
- **适用于**:
  - ✅ Android SDK 模拟器（通过 Visual Studio 或 Android Studio）
  - ❌ 雷电模拟器（无法连接）
  - ❌ 其他第三方模拟器
- **大小**: 58 MB
- **生成时间**: 2026-03-20 09:27

---

## 🎯 如何选择

### 使用雷电模拟器？
→ 使用 `MyPlan-v1.0-LDPlayer.apk`

### 使用 Visual Studio 的 Android Device Manager？
→ 使用 `MyPlan-v1.0.apk`

### 使用真机？
→ 需要生成新版本（使用电脑实际 IP）

---

## 📋 版本对比

| 特性 | LDPlayer 版本 | SDK 模拟器版本 |
|------|--------------|---------------|
| 雷电模拟器 | ✅ 支持 | ❌ 不支持 |
| Android SDK 模拟器 | ❌ 不支持 | ✅ 支持 |
| 夜神/MuMu 模拟器 | ✅ 支持 | ❌ 不支持 |
| 真机 | ❌ 不支持 | ❌ 不支持 |
| API 地址 | localhost:5247 | 10.0.2.2:5247 |

---

## 🚀 快速安装

### 雷电模拟器

```bash
# 运行安装助手
D:\T8\MyPlan\install-ldplayer.bat

# 或手动拖拽
# 将 MyPlan-v1.0-LDPlayer.apk 拖到雷电模拟器窗口
```

### Android SDK 模拟器

```bash
# 通过 Visual Studio
# 1. 打开 MyPlan.Mobile.csproj
# 2. 选择模拟器
# 3. 按 F5

# 或使用命令行
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet build -t:Run -f net9.0-android
```

---

## 🔄 生成真机版本

如果需要在真机上使用：

### 1. 获取电脑 IP
```bash
ipconfig
```
例如：192.168.1.100

### 2. 修改 API 地址

编辑 `MyPlan.Mobile/Services/PlanApiService.cs`：
```csharp
private const string BaseUrl = "http://192.168.1.100:5247";
```

### 3. 构建 APK
```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk
cp bin/Release/net9.0-android/com.myplan.mobile-Signed.apk D:\T8\MyPlan\MyPlan-v1.0-RealDevice.apk
```

### 4. 配置防火墙
```bash
netsh advfirewall firewall add rule name="MyPlan API" dir=in action=allow protocol=TCP localport=5247
```

---

## 📊 技术细节

### API 地址说明

**localhost / 127.0.0.1**
- 指向本机
- 雷电等第三方模拟器可以直接访问主机的 localhost

**10.0.2.2**
- Android SDK 模拟器的特殊地址
- 映射到主机的 127.0.0.1
- 只在 Android SDK 模拟器中有效

**192.168.x.x**
- 局域网 IP 地址
- 真机需要使用
- 需要手机和电脑在同一网络

---

## 🔧 配置文件位置

所有版本的配置都在：
```
MyPlan.Mobile/Services/PlanApiService.cs
第 9 行: private const string BaseUrl = "...";
```

修改后需要重新构建 APK。

---

## 📝 版本历史

### v1.0 (2026-03-20)
- ✅ 初始版本
- ✅ 基本 CRUD 功能
- ✅ MVVM 架构
- ✅ 下拉刷新
- ✅ 滑动删除
- ✅ 生成雷电模拟器版本
- ✅ 生成 SDK 模拟器版本

---

## 💡 提示

1. **不要混用版本** - 每个模拟器使用对应的版本
2. **API 必须运行** - 安装前确保 API 在运行
3. **网络连接** - 确保模拟器能访问主机网络
4. **防火墙** - 如果连接失败，检查防火墙设置

---

## 📞 需要帮助？

查看详细文档：
- 雷电模拟器: `D:\T8\MyPlan\LDPLAYER_GUIDE.md`
- 通用安装: `D:\T8\MyPlan\APK_INSTALL_GUIDE.md`
- 模拟器选择: `D:\T8\MyPlan\EMULATOR_GUIDE.md`
