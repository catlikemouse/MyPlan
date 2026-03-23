#!/bin/bash

# MyPlan API 部署脚本

set -e

echo "开始部署 MyPlan API..."

# 配置变量
APP_NAME="myplan-api"
DEPLOY_PATH="/var/www/myplan"
SERVICE_FILE="myplan-api.service"

# 检查是否以 root 权限运行
if [ "$EUID" -ne 0 ]; then
    echo "请使用 sudo 运行此脚本"
    exit 1
fi

# 停止服务（如果正在运行）
if systemctl is-active --quiet $APP_NAME; then
    echo "停止现有服务..."
    systemctl stop $APP_NAME
fi

# 创建部署目录
echo "创建部署目录..."
mkdir -p $DEPLOY_PATH

# 发布应用
echo "发布应用..."
cd MyPlan.Api
dotnet publish -c Release -o $DEPLOY_PATH --self-contained false

# 设置权限
echo "设置权限..."
chown -R www-data:www-data $DEPLOY_PATH
chmod -R 755 $DEPLOY_PATH

# 复制 systemd 服务文件
echo "配置 systemd 服务..."
cp deployment/$SERVICE_FILE /etc/systemd/system/

# 重新加载 systemd
systemctl daemon-reload

# 启用并启动服务
echo "启动服务..."
systemctl enable $APP_NAME
systemctl start $APP_NAME

# 检查服务状态
echo "检查服务状态..."
systemctl status $APP_NAME

echo "部署完成！"
echo "使用以下命令查看日志："
echo "  journalctl -u $APP_NAME -f"
