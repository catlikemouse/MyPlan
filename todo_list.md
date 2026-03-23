# MyPlan 待办事项

## 未完成功能单元

### Unit 5: 提醒功能

**优先级**: 中

**后端改动**：
- `MyPlan.Api/Models/PlanItem.cs` - 添加 `ReminderEnabled`（bool）和 `ReminderTime`（string?）属性
- `MyPlan.Api/Services/DatabaseInitializer.cs` - 添加 Migration v5：
  ```sql
  ALTER TABLE PlanItems ADD COLUMN ReminderEnabled INTEGER NOT NULL DEFAULT 0;
  ALTER TABLE PlanItems ADD COLUMN ReminderTime TEXT;
  ```
- `MyPlan.Api/Services/PlanService.cs` - 更新所有 SELECT/INSERT/UPDATE 语句包含新字段
- `MyPlan.Api/Program.cs` - 添加端点：
  ```
  GET /api/plans/reminders/upcoming  # 获取即将到期（24h内）的已启用提醒计划
  ```

**前端改动**：
- `MyPlan.Mobile/Services/INotificationService.cs` - 新建通知服务接口
- `MyPlan.Mobile/Services/NotificationService.cs` - 新建实现（使用 Plugin.LocalNotification 或 MAUI 内置）
- `MyPlan.Mobile/Platforms/Android/MainActivity.cs` - 请求 POST_NOTIFICATIONS 权限（Android 13+）
- `MyPlan.Mobile/ViewModels/PlanDetailViewModel.cs` - 添加 ReminderEnabled/ReminderTime 属性
- `MyPlan.Mobile/Views/PlanDetailPage.xaml` - 添加提醒开关和时间选择器
- `MyPlan.Mobile/MauiProgram.cs` - 注册通知服务

**NuGet 包**：
```
dotnet add D:\T8\MyPlan\MyPlan.Mobile package Plugin.LocalNotification
```

---

### Unit 9: 进度分析图表

**优先级**: 低

**说明**：统计页面（StatisticsPage.xaml）已有数据展示，但缺少可视化图表。

**改动**：
- `MyPlan.Mobile/Views/StatisticsPage.xaml` - 添加折线图（7日趋势）和饼图（分类/优先级分布）
- `MyPlan.Mobile/Helpers/ChartHelper.cs`（可选）- 图表数据转换辅助类

**推荐图表库（二选一）**：

选项 A - Microcharts（轻量）：
```
dotnet add D:\T8\MyPlan\MyPlan.Mobile package Microcharts.Maui
```

选项 B - LiveCharts2（功能丰富）：
```
dotnet add D:\T8\MyPlan\MyPlan.Mobile package LiveChartsCore.SkiaSharpView.Maui
```

**StatisticsViewModel 已有数据**：
- `DailyTrend`（List<DailyStats>）- 可用于折线图
- `CategoryStats`（ObservableCollection<CategoryStat>）- 可用于饼图
- `PriorityStats`（ObservableCollection<PriorityStat>）- 可用于柱状图

---

## 其他可能的优化

- [ ] 移动端分页加载（计划数量大时性能优化）
- [ ] 分类颜色在移动端显示（目前后端有 Color 字段但前端未使用）
- [ ] 计划导出功能（CSV/JSON）
- [ ] 深色模式支持
- [ ] Linux 部署配置更新（添加新的环境变量/端口配置）
