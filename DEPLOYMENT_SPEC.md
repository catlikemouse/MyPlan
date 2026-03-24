# MyPlan 部署规格书

**版本**: v1.1.0
**日期**: 2026-03-24
**仓库**: https://github.com/catlikemouse/MyPlan

---

## 一、系统架构

```
┌─────────────────────────────────┐
│   Android 客户端 (MAUI APK)      │
│   com.myplan.mobile             │
└────────────┬────────────────────┘
             │ HTTP REST API
             ▼
┌─────────────────────────────────┐
│   MyPlan.Api (ASP.NET Core 9)   │
│   端口: 5247                     │
└────────────┬────────────────────┘
             │ Dapper + SQLite
             ▼
┌─────────────────────────────────┐
│   myplan.db (SQLite 数据库)      │
└─────────────────────────────────┘
```

---

## 二、后端 API 部署

### 2.1 系统要求

| 项目 | 要求 |
|------|------|
| 操作系统 | Windows 10+ / Ubuntu 20.04+ / macOS 12+ |
| 运行时 | .NET 9.0 Runtime |
| 内存 | 最低 512MB，推荐 1GB |
| 磁盘 | 最低 200MB |
| 端口 | 5247 (HTTP) |

### 2.2 本地开发启动

```bash
cd D:\T8\MyPlan\MyPlan.Api
dotnet run
# API 运行于 http://localhost:5247
# Swagger UI: http://localhost:5247
```

### 2.3 生产环境发布

```bash
# 发布为自包含单文件
cd D:\T8\MyPlan\MyPlan.Api
dotnet publish -c Release -r linux-x64 --self-contained true -o ./publish

# 启动
./publish/MyPlan.Api
```

### 2.4 Linux Systemd 服务部署

```bash
# 复制文件
sudo cp -r ./publish /opt/myplan-api
sudo cp deployment/myplan-api.service /etc/systemd/system/

# 启用并启动
sudo systemctl daemon-reload
sudo systemctl enable myplan-api
sudo systemctl start myplan-api
sudo systemctl status myplan-api
```

**myplan-api.service 内容（见 deployment/myplan-api.service）**

### 2.5 Nginx 反向代理配置

```nginx
server {
    listen 80;
    server_name your-domain.com;

    location / {
        proxy_pass http://localhost:5247;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
    }
}
```

### 2.6 环境变量

| 变量名 | 说明 | 默认值 |
|--------|------|--------|
| `ASPNETCORE_ENVIRONMENT` | 运行环境 | `Production` |
| `ASPNETCORE_URLS` | 监听地址 | `http://+:5247` |

---

## 三、数据库规格

### 3.1 数据库文件

- **类型**: SQLite
- **路径**: `{API运行目录}/myplan.db`
- **迁移**: 启动时自动执行（DatabaseInitializer.cs）

### 3.2 迁移版本历史

| 版本 | 内容 |
|------|------|
| v0 | 初始表: PlanItems (Id, Title, Content, CreatedAt, IsCompleted, AiFeedback) |
| v1 | PlanItems 添加 Priority 列 |
| v2 | PlanItems 添加 Category 列；新建 Categories 表 |
| v3 | PlanItems 添加 DueDate 列 |
| v4 | 新建 SubTasks 表 |
| v5 | PlanItems 添加 ReminderEnabled、ReminderTime 列 |

### 3.3 表结构

**PlanItems**
```sql
CREATE TABLE PlanItems (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    Title           TEXT NOT NULL,
    Content         TEXT NOT NULL,
    CreatedAt       TEXT NOT NULL,
    IsCompleted     INTEGER NOT NULL DEFAULT 0,
    AiFeedback      TEXT NOT NULL DEFAULT '',
    Priority        INTEGER NOT NULL DEFAULT 2,  -- 1=低 2=中 3=高
    Category        TEXT NOT NULL DEFAULT '未分类',
    DueDate         TEXT,
    ReminderEnabled INTEGER NOT NULL DEFAULT 0,
    ReminderTime    TEXT
);
```

**Categories**
```sql
CREATE TABLE Categories (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Name      TEXT NOT NULL UNIQUE,
    Color     TEXT NOT NULL,
    Icon      TEXT,
    SortOrder INTEGER NOT NULL DEFAULT 0
);
```

**SubTasks**
```sql
CREATE TABLE SubTasks (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    PlanItemId  INTEGER NOT NULL,
    Title       TEXT NOT NULL,
    IsCompleted INTEGER NOT NULL DEFAULT 0,
    SortOrder   INTEGER NOT NULL DEFAULT 0,
    CreatedAt   TEXT NOT NULL,
    FOREIGN KEY (PlanItemId) REFERENCES PlanItems(Id) ON DELETE CASCADE
);
```

---

## 四、API 端点清单

### 计划管理

| 方法 | 端点 | 说明 |
|------|------|------|
| GET | `/api/plans` | 获取所有计划（支持过滤/排序） |
| GET | `/api/plans/{id}` | 获取指定计划 |
| POST | `/api/plans` | 创建计划 |
| PUT | `/api/plans/{id}` | 更新计划 |
| DELETE | `/api/plans/{id}` | 删除计划 |
| PUT | `/api/plans/{id}/toggle` | 切换完成状态 |
| PATCH | `/api/plans/{id}/priority` | 更新优先级 |
| PATCH | `/api/plans/{id}/duedate` | 更新截止日期 |
| GET | `/api/plans/reminders/upcoming` | 获取 24h 内到期提醒 |

### 过滤参数 (GET /api/plans)

| 参数 | 类型 | 说明 |
|------|------|------|
| `search` | string | 标题/内容关键词 |
| `isCompleted` | bool | 完成状态过滤 |
| `category` | string | 分类过滤 |
| `priority` | int | 优先级过滤 (1/2/3) |
| `sortBy` | string | 排序字段 (id/priority/duedate/createdat) |
| `sortOrder` | string | 排序方向 (asc/desc) |

### 分类管理

| 方法 | 端点 | 说明 |
|------|------|------|
| GET | `/api/categories` | 获取所有分类 |
| POST | `/api/categories` | 创建分类 |
| PUT | `/api/categories/{id}` | 更新分类 |
| DELETE | `/api/categories/{id}` | 删除分类 |

### 子任务管理

| 方法 | 端点 | 说明 |
|------|------|------|
| GET | `/api/plans/{planId}/subtasks` | 获取子任务列表 |
| POST | `/api/plans/{planId}/subtasks` | 创建子任务 |
| DELETE | `/api/subtasks/{id}` | 删除子任务 |
| PUT | `/api/subtasks/{id}/toggle` | 切换子任务完成状态 |

### 统计与 AI

| 方法 | 端点 | 说明 |
|------|------|------|
| GET | `/api/statistics` | 获取整体统计 |
| GET | `/api/statistics/today` | 获取今日统计 |
| GET | `/api/plans/{id}/ai-suggestions` | 获取 AI 建议 |
| POST | `/api/plans/{id}/ai-feedback` | 保存 AI 反馈 |
| GET | `/` | 健康检查 |

---

## 五、Android APK 部署

### 5.1 APK 信息

| 项目 | 值 |
|------|----|
| 包名 | `com.myplan.mobile` |
| 版本号 | 1.0 |
| 显示版本 | 1.0 |
| 文件名 | `MyPlan-v1.1.0.apk` |
| 大小 | ~58MB |
| 最低 Android | API 21 (Android 5.0) |
| 目标 Android | API 35 |

### 5.2 构建命令

```bash
cd D:\T8\MyPlan\MyPlan.Mobile
dotnet publish -f net9.0-android -c Release
# APK 输出: bin\Release\net9.0-android\com.myplan.mobile-Signed.apk
```

### 5.3 安装方法

**方法 A：ADB 安装（推荐）**
```bash
adb install MyPlan-v1.1.0.apk
# 覆盖安装
adb install -r MyPlan-v1.1.0.apk
```

**方法 B：直接传输**
1. 将 APK 复制到手机存储
2. 在文件管理器中点击安装
3. 需要开启「允许安装未知来源应用」

**方法 C：雷电模拟器**
```bash
adb connect 127.0.0.1:5555
adb install MyPlan-v1.1.0.apk
```

### 5.4 配置 API 地址

默认连接 `http://localhost:5247`。
修改文件: `MyPlan.Mobile/Services/PlanApiService.cs`
```csharp
private const string BaseUrl = "http://YOUR_SERVER_IP:5247";
```

---

## 六、完整功能列表

| 功能 | 状态 | 说明 |
|------|------|------|
| 计划 CRUD | ✅ | 创建/读取/更新/删除 |
| 优先级系统 | ✅ | 低/中/高三级 |
| 分类系统 | ✅ | 自定义分类管理 |
| 搜索过滤 | ✅ | 多维度搜索排序 |
| 截止日期 | ✅ | 日期选择器 |
| 提醒功能 | ✅ | 提醒时间存储（通知推送待实现）|
| 计划编辑 | ✅ | 完整编辑页面 |
| 子任务 | ✅ | 检查清单，支持进度显示 |
| 统计分析 | ✅ | 完成率/逾期/分类统计 |
| 进度图表 | ✅ | 分类/优先级条形图 |
| AI 建议 | ✅ | 基于规则的智能建议 |

---

## 七、已知限制与待优化

| 项目 | 说明 |
|------|------|
| 本地通知推送 | 数据已存储，Android 通知推送待实现（需 Plugin.LocalNotification）|
| 图表库 | 当前使用 ProgressBar，可升级为 Microcharts/LiveCharts2 |
| 分页加载 | 计划量大时建议实现分页（API 已支持）|
| 分类颜色 | 后端有 Color 字段，前端暂未显示 |
| 导出功能 | CSV/JSON 导出待实现 |
| 深色模式 | 待实现 |
| iOS 支持 | 需配置 Apple 开发者证书 |

---

## 八、Git 推送命令（国内网络）

GitHub HTTPS 被 GFW 干扰，使用 SSH over HTTPS (443)：

```bash
GIT_SSH_COMMAND='ssh -i ~/.ssh/github_myplan -o StrictHostKeyChecking=no -o ServerAliveInterval=30 -o ServerAliveCountMax=10' \
  git push ssh://git@ssh.github.com:443/catlikemouse/MyPlan.git main
```

---

## 九、版本历史

| 版本 | 日期 | 内容 |
|------|------|------|
| v1.0.0 | 2026-03-23 | 初始版本，实现 8 个功能单元 |
| v1.1.0 | 2026-03-24 | 新增提醒功能（Unit 5）、进度图表（Unit 9）|
