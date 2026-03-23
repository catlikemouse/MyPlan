# MyPlan API 部署指南

## 前置要求

- Ubuntu/Debian Linux 系统
- .NET 9.0 Runtime
- Nginx（可选，用于反向代理）

## 安装 .NET 9.0 Runtime

```bash
# 添加 Microsoft 包存储库
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# 安装 .NET Runtime
sudo apt-get update
sudo apt-get install -y aspnetcore-runtime-9.0
```

## 部署步骤

### 1. 使用自动部署脚本

```bash
cd /d/T8/MyPlan
sudo chmod +x deployment/deploy.sh
sudo ./deployment/deploy.sh
```

### 2. 手动部署

#### 2.1 发布应用

```bash
cd MyPlan.Api
dotnet publish -c Release -o /var/www/myplan
```

#### 2.2 配置 systemd 服务

```bash
sudo cp deployment/myplan-api.service /etc/systemd/system/
sudo systemctl daemon-reload
sudo systemctl enable myplan-api
sudo systemctl start myplan-api
```

#### 2.3 检查服务状态

```bash
sudo systemctl status myplan-api
```

### 3. 配置 Nginx 反向代理（可选）

```bash
# 安装 Nginx
sudo apt-get install -y nginx

# 复制配置文件
sudo cp deployment/nginx.conf /etc/nginx/sites-available/myplan
sudo ln -s /etc/nginx/sites-available/myplan /etc/nginx/sites-enabled/

# 测试配置
sudo nginx -t

# 重启 Nginx
sudo systemctl restart nginx
```

## 服务管理命令

```bash
# 启动服务
sudo systemctl start myplan-api

# 停止服务
sudo systemctl stop myplan-api

# 重启服务
sudo systemctl restart myplan-api

# 查看服务状态
sudo systemctl status myplan-api

# 查看日志
sudo journalctl -u myplan-api -f
```

## 配置说明

### 端口配置

默认端口：5000

修改端口：编辑 `/var/www/myplan/appsettings.json`

```json
{
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://localhost:5000"
      }
    }
  }
}
```

### 数据库位置

SQLite 数据库文件位置：`/var/www/myplan/myplan.db`

## 故障排查

### 查看日志

```bash
# 查看应用日志
sudo journalctl -u myplan-api -n 100

# 实时查看日志
sudo journalctl -u myplan-api -f
```

### 常见问题

1. **权限问题**：确保 www-data 用户有读写权限
   ```bash
   sudo chown -R www-data:www-data /var/www/myplan
   ```

2. **端口被占用**：检查端口 5000 是否被占用
   ```bash
   sudo netstat -tlnp | grep 5000
   ```

3. **防火墙设置**：确保防火墙允许相应端口
   ```bash
   sudo ufw allow 5000
   sudo ufw allow 80
   ```
