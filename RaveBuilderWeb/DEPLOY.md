# 发疯文学生成器 Web 版 - 部署指南

## 服务器信息
- 服务器 IP: 8.163.21.36
- 域名: antientropy.xin
- 用户: admin

## 部署步骤

### 1. 在本地发布应用

```bash
cd /home/zby/CsharpSpace/RaveBuilderWeb/RaveBuilderWeb

# 发布为独立部署（包含运行时，不需要服务器安装 .NET）
dotnet publish -c Release -r linux-x64 --self-contained true -o ./publish

# 复制 wwwroot 和 Data
cp -r wwwroot publish/
cp -r Data publish/

# 打包
cd publish
tar -czf /tmp/rave-web.tar.gz .
```

### 2. 上传到服务器

```bash
scp /tmp/rave-web.tar.gz admin@8.163.21.36:/tmp/
```

### 3. 在服务器上部署

SSH 登录服务器后执行：

```bash
# 创建部署目录
sudo mkdir -p /home/admin/rave-web
sudo chown admin:admin /home/admin/rave-web

# 解压
cd /home/admin/rave-web
tar -xzf /tmp/rave-web.tar.gz

# 设置执行权限
chmod +x RaveBuilderWeb
```

### 4. 创建 Systemd 服务

```bash
sudo tee /etc/systemd/system/rave-web.service << 'EOF'
[Unit]
Description=RaveBuilder Web - 发疯文学生成器
After=network.target

[Service]
Type=simple
User=admin
WorkingDirectory=/home/admin/rave-web
ExecStart=/home/admin/rave-web/RaveBuilderWeb --urls=http://0.0.0.0:5081
Restart=always
RestartSec=10
Environment=DOTNET_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
EOF

# 启动服务
sudo systemctl daemon-reload
sudo systemctl enable rave-web
sudo systemctl start rave-web

# 检查状态
sudo systemctl status rave-web
```

### 5. 配置 Nginx 反向代理

```bash
sudo tee /etc/nginx/conf.d/rave-web.conf << 'EOF'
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

# 测试并重载 Nginx
sudo nginx -t && sudo systemctl reload nginx
```

### 6. 配置 DNS

在阿里云 DNS 控制台添加：
- 类型: A 记录
- 主机记录: rave
- 记录值: 8.163.21.36

### 7. 访问测试

- 直接访问: http://8.163.21.36:5081
- 通过域名: http://rave.antientropy.xin

## 更新部署

```bash
# 在本地
dotnet publish -c Release -r linux-x64 --self-contained true -o ./publish
cp -r wwwroot publish/
cp -r Data publish/
cd publish && tar -czf /tmp/rave-web.tar.gz .
scp /tmp/rave-web.tar.gz admin@8.163.21.36:/tmp/

# 在服务器
sudo systemctl stop rave-web
cd /home/admin/rave-web
rm -rf *
tar -xzf /tmp/rave-web.tar.gz
chmod +x RaveBuilderWeb
sudo systemctl start rave-web
```

## 日志查看

```bash
# 查看服务日志
sudo journalctl -u rave-web -f

# 查看 Nginx 日志
sudo tail -f /var/log/nginx/access.log
sudo tail -f /var/log/nginx/error.log
```
