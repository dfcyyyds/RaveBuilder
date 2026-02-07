#!/bin/bash

# 发疯文学生成器 Web 版 - 部署脚本
# 服务器：阿里云轻量服务器 (8.163.21.36)

set -e

echo "========================================="
echo "  发疯文学生成器 Web 版 - 部署脚本"
echo "========================================="

# 配置
SERVER_USER="admin"
SERVER_HOST="8.163.21.36"
APP_NAME="RaveBuilderWeb"
DEPLOY_DIR="/home/admin/rave-web"
SERVICE_PORT="5081"

# 本地路径
PROJECT_DIR="/home/zby/CsharpSpace/RaveBuilderWeb/RaveBuilderWeb"
PUBLISH_DIR="$PROJECT_DIR/bin/Release/net9.0/linux-x64/publish"

echo ""
echo "步骤 1: 发布应用程序..."
echo "-----------------------------------------"
cd "$PROJECT_DIR"
dotnet publish -c Release -r linux-x64 --self-contained false -o "$PUBLISH_DIR"

echo ""
echo "步骤 2: 复制 wwwroot 和 Data 文件..."
echo "-----------------------------------------"
cp -r wwwroot "$PUBLISH_DIR/"
cp -r Data "$PUBLISH_DIR/"

echo ""
echo "步骤 3: 打包应用程序..."
echo "-----------------------------------------"
cd "$PUBLISH_DIR"
tar -czf /tmp/rave-web.tar.gz .

echo ""
echo "步骤 4: 上传到服务器..."
echo "-----------------------------------------"
scp /tmp/rave-web.tar.gz $SERVER_USER@$SERVER_HOST:/tmp/

echo ""
echo "步骤 5: 在服务器上部署..."
echo "-----------------------------------------"
ssh $SERVER_USER@$SERVER_HOST << 'ENDSSH'
# 停止现有服务
sudo systemctl stop rave-web 2>/dev/null || true

# 创建部署目录
sudo mkdir -p /home/admin/rave-web
sudo chown admin:admin /home/admin/rave-web

# 解压新版本
cd /home/admin/rave-web
rm -rf *
tar -xzf /tmp/rave-web.tar.gz

# 创建 systemd 服务文件
sudo tee /etc/systemd/system/rave-web.service > /dev/null << 'EOF'
[Unit]
Description=RaveBuilder Web - 发疯文学生成器
After=network.target

[Service]
Type=simple
User=admin
WorkingDirectory=/home/admin/rave-web
ExecStart=/usr/bin/dotnet /home/admin/rave-web/RaveBuilderWeb.dll --urls=http://0.0.0.0:5081
Restart=always
RestartSec=10
Environment=DOTNET_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
EOF

# 重新加载 systemd 并启动服务
sudo systemctl daemon-reload
sudo systemctl enable rave-web
sudo systemctl start rave-web

# 检查状态
sudo systemctl status rave-web --no-pager

# 配置 Nginx 反向代理
sudo tee /etc/nginx/conf.d/rave-web.conf > /dev/null << 'EOF'
server {
    listen 80;
    server_name rave.antientropy.xin;

    location / {
        proxy_pass http://127.0.0.1:5081;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
EOF

# 重新加载 Nginx
sudo nginx -t && sudo systemctl reload nginx

echo ""
echo "部署完成！"
echo "请访问: http://rave.antientropy.xin"
ENDSSH

echo ""
echo "========================================="
echo "  部署完成！"
echo "========================================="
echo ""
echo "访问地址:"
echo "  - 直接访问: http://$SERVER_HOST:$SERVICE_PORT"
echo "  - 通过域名: http://rave.antientropy.xin (需配置 DNS)"
echo ""
