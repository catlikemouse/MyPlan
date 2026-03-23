# Android 模拟器安装指南

## 你的情况

✅ **Android SDK 已安装**: `C:\Program Files (x86)\Android\android-sdk`
❓ **Android 模拟器**: 需要检查或安装

---

## 推荐方案对比

| 方案 | 优点 | 缺点 | 推荐度 |
|------|------|------|--------|
| **Visual Studio** | 集成度高，一站式 | 需要下载镜像 | ⭐⭐⭐⭐⭐ |
| **Android Studio** | 官方工具，功能完整 | 体积大（~1GB） | ⭐⭐⭐⭐ |
| **Windows Subsystem for Android** | 原生 Windows 11 | 仅 Windows 11 | ⭐⭐⭐⭐ |
| **BlueStacks** | 轻量，游戏优化 | 广告，非开发用 | ⭐⭐⭐ |
| **真机** | 真实体验，无需安装 | 需要物理设备 | ⭐⭐⭐⭐⭐ |

---

## 方案 1：Visual Studio 管理模拟器（最推荐）

### 优点
- ✅ 与开发环境完全集成
- ✅ 一键启动和调试
- ✅ 你已经有 Visual Studio 和 Android SDK
- ✅ 无需额外软件

### 安装步骤

#### 1. 打开 Visual Studio

#### 2. 打开 Android Device Manager
- 菜单：**工具** > **Android** > **Android Device Manager**
- 或按快捷键：`Ctrl + Shift + D`

#### 3. 创建虚拟设备
1. 点击 **+ 新建**
2. 选择设备配置（推荐）：
   - **Base Device**: Pixel 5
   - **OS**: Android 13.0 (API 33) 或更高
   - **Name**: MyPlan_Emulator
3. 点击 **创建**
4. 等待系统镜像下载（首次需要下载，约 1-2GB）

#### 4. 启动模拟器
1. 在 Device Manager 中找到创建的设备
2. 点击 **启动** 按钮
3. 等待模拟器启动（首次较慢）

#### 5. 运行应用
```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet build -t:Run -f net9.0-android
```

或在 Visual Studio 中：
1. 打开 `MyPlan.Mobile.csproj`
2. 在工具栏选择刚创建的模拟器
3. 按 F5

---

## 方案 2：Android Studio（官方工具）

### 适用场景
- 需要更多 Android 开发工具
- 需要测试不同 Android 版本
- 需要高级调试功能

### 安装步骤

#### 1. 下载 Android Studio
- 官网：https://developer.android.com/studio
- 国内镜像：https://developer.android.google.cn/studio
- 大小：约 1GB

#### 2. 安装
1. 运行安装程序
2. 选择 **Standard** 安装
3. 等待下载 SDK 和模拟器组件

#### 3. 创建 AVD（Android Virtual Device）
1. 打开 Android Studio
2. 点击 **More Actions** > **Virtual Device Manager**
3. 点击 **Create Device**
4. 选择设备（推荐 Pixel 5）
5. 选择系统镜像（推荐 API 33）
6. 点击 **Finish**

#### 4. 启动模拟器
1. 在 AVD Manager 中点击 ▶️ 启动
2. 等待模拟器启动

#### 5. 运行应用
```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet build -t:Run -f net9.0-android
```

---

## 方案 3：Windows Subsystem for Android（Windows 11）

### 前提条件
- ✅ Windows 11
- ✅ 启用虚拟化

### 优点
- 原生 Windows 集成
- 性能好
- 无需额外模拟器

### 安装步骤

#### 1. 检查 Windows 版本
```bash
winver
```
需要 Windows 11 22000 或更高

#### 2. 安装 WSA
1. 打开 **Microsoft Store**
2. 搜索 **Windows Subsystem for Android**
3. 点击 **安装**

#### 3. 启用开发者模式
1. 打开 **Windows Subsystem for Android** 应用
2. 启用 **开发者模式**
3. 记下 IP 地址（例如：127.0.0.1:58526）

#### 4. 连接 ADB
```bash
adb connect 127.0.0.1:58526
```

#### 5. 运行应用
```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet build -t:Run -f net9.0-android
```

---

## 方案 4：使用真机（最简单）

### 优点
- ✅ 无需安装模拟器
- ✅ 真实设备体验
- ✅ 性能最好
- ✅ 立即可用

### 步骤

#### 1. 启用开发者选项
1. 打开手机 **设置**
2. 进入 **关于手机**
3. 连续点击 **版本号** 7 次
4. 返回设置，找到 **开发者选项**

#### 2. 启用 USB 调试
1. 进入 **开发者选项**
2. 启用 **USB 调试**
3. 启用 **USB 安装**（如果有）

#### 3. 连接手机
1. 用 USB 线连接手机到电脑
2. 手机上允许 USB 调试授权

#### 4. 验证连接
```bash
# 需要先配置 adb 到 PATH，或使用完整路径
"C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" devices
```

应该看到你的设备列表

#### 5. 修改 API 地址

**重要**：真机需要使用电脑的实际 IP 地址

1. 获取电脑 IP：
```bash
ipconfig
```
查找 "IPv4 地址"，例如：192.168.1.100

2. 编辑 `MyPlan.Mobile/Services/PlanApiService.cs`：
```csharp
// 修改为你的电脑 IP
private const string BaseUrl = "http://192.168.1.100:5247";
```

3. 配置防火墙：
```bash
netsh advfirewall firewall add rule name="MyPlan API" dir=in action=allow protocol=TCP localport=5247
```

#### 6. 重新构建并运行
```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet clean
dotnet build -t:Run -f net9.0-android
```

---

## 方案 5：第三方模拟器（不推荐用于开发）

### BlueStacks
- 官网：https://www.bluestacks.com
- 优点：轻量，易用
- 缺点：有广告，主要面向游戏

### NoxPlayer
- 官网：https://www.bignox.com
- 优点：免费，性能好
- 缺点：开发调试支持有限

### LDPlayer
- 官网：https://www.ldplayer.net
- 优点：轻量
- 缺点：主要面向游戏

**注意**：这些模拟器主要用于游戏，开发调试功能有限，不推荐用于应用开发。

---

## 快速决策指南

### 如果你想要最简单的方案
→ **使用真机**（5 分钟设置）

### 如果你只用 Visual Studio 开发
→ **Visual Studio Device Manager**（10-20 分钟设置）

### 如果你需要测试多个 Android 版本
→ **Android Studio**（30 分钟设置）

### 如果你用 Windows 11
→ **Windows Subsystem for Android**（15 分钟设置）

---

## 推荐配置

### 最小配置
- **RAM**: 8GB（模拟器需要 2-4GB）
- **存储**: 10GB 可用空间
- **CPU**: 支持虚拟化（Intel VT-x 或 AMD-V）

### 推荐配置
- **RAM**: 16GB 或更多
- **存储**: 20GB SSD
- **CPU**: 4 核或更多

---

## 验证安装

### 检查 ADB
```bash
"C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" version
```

### 列出设备
```bash
"C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" devices
```

应该看到：
- 模拟器：`emulator-5554`
- 真机：设备序列号

---

## 故障排查

### 问题 1：模拟器启动失败

**原因**：虚拟化未启用

**解决方案**：
1. 重启电脑进入 BIOS
2. 启用 Intel VT-x 或 AMD-V
3. 保存并重启

### 问题 2：找不到设备

**解决方案**：
```bash
# 重启 ADB
"C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" kill-server
"C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" start-server
"C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" devices
```

### 问题 3：应用安装失败

**解决方案**：
```bash
# 清理并重新构建
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet clean
dotnet build -f net9.0-android
dotnet build -t:Run -f net9.0-android
```

---

## 我的推荐

基于你的情况（已有 Visual Studio 和 Android SDK）：

### 🥇 第一选择：Visual Studio Device Manager
- 最集成的体验
- 无需额外软件
- 适合 .NET MAUI 开发

### 🥈 第二选择：使用真机
- 最快速的方案
- 真实设备体验
- 只需 5 分钟设置

### 🥉 第三选择：Android Studio
- 如果需要更多 Android 工具
- 更灵活的配置选项

---

## 下一步

1. **选择一个方案**
2. **按照步骤安装/配置**
3. **验证设备连接**
4. **运行应用**：
   ```bash
   cd D:\T8\MyPlan\MyPlan.Mobile
   dotnet build -t:Run -f net9.0-android
   ```

需要帮助设置吗？告诉我你选择哪个方案！
