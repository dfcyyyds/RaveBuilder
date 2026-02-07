# 发疯文学生成器

一个基于 ASP.NET Core 的"发疯文学"文案生成器，结合模板引擎和马尔可夫链算法，自动生成具有情绪张力的网络文学风格文案。

## 功能特性

- 支持单条和批量生成文案
- 可调节"疯癫程度"、文本长度、重复率等参数
- 混合使用模板引擎和马尔可夫链两种生成方式
- 内置敏感词过滤
- 响应式 Web 界面，支持移动端访问
- 前后端分离架构，提供 RESTful API

## 技术栈

**后端**
- ASP.NET Core 9.0
- 马尔可夫链文本生成
- 模板引擎 + 词库替换

**前端**
- 原生 HTML/CSS/JavaScript
- 响应式设计
- 暗色主题界面

## 项目结构

```
RaveBuilderWeb/
├── Controllers/
│   └── GeneratorController.cs    # API 控制器
├── Services/
│   ├── RaveGeneratorService.cs   # 核心生成服务
│   ├── TemplateService.cs        # 模板引擎
│   ├── LexiconService.cs         # 词库管理
│   ├── MarkovChainService.cs     # 马尔可夫链
│   └── PostProcessor.cs          # 后处理器
├── Domain/
│   └── ...                       # 数据模型
├── Data/
│   ├── templates.json            # 文案模板
│   ├── lexicon.json              # 词库
│   ├── markov_model.json         # 马尔可夫模型
│   └── sensitive_words.json      # 敏感词表
├── wwwroot/
│   └── index.html                # 前端页面
└── Program.cs                    # 应用入口
```

## 快速开始

### 环境要求

- .NET 9.0 SDK 或更高版本

### 本地运行

```bash
cd RaveBuilderWeb
dotnet run
```

应用默认在 `http://localhost:5081` 启动。

### 发布部署

```bash
dotnet publish -c Release -o ./publish
```

将 `publish` 目录下的文件部署到服务器即可。

## API 接口

### 生成单条文案

```
POST /api/generator/single
Content-Type: application/json

{
    "crazyLevel": 70,
    "minLength": 50,
    "maxLength": 200,
    "repetitionRate": 30,
    "useMarkovChain": true,
    "useHybridMode": true,
    "enableSensitiveFilter": true
}
```

### 批量生成

```
POST /api/generator/batch
Content-Type: application/json

{
    "crazyLevel": 70,
    "minLength": 50,
    "maxLength": 200,
    "batchSize": 10,
    ...
}
```

### 获取状态

```
GET /api/generator/status
```

## 参数说明

| 参数                  | 类型 | 范围           | 说明                     |
| --------------------- | ---- | -------------- | ------------------------ |
| crazyLevel            | int  | 0-100          | 疯癫程度，影响用词激烈度 |
| minLength             | int  | 20-1000        | 最小文本长度             |
| maxLength             | int  | minLength-2000 | 最大文本长度             |
| repetitionRate        | int  | 0-100          | 重复元素比例             |
| useMarkovChain        | bool | -              | 是否使用马尔可夫链       |
| useHybridMode         | bool | -              | 是否使用混合模式         |
| enableSensitiveFilter | bool | -              | 是否启用敏感词过滤       |
| batchSize             | int  | 1-30           | 批量生成数量             |

## 部署配置

### Systemd 服务

创建 `/etc/systemd/system/rave-web.service`：

```ini
[Unit]
Description=Rave Web Application
After=network.target

[Service]
Type=notify
WorkingDirectory=/home/admin/rave-web
ExecStart=/usr/share/dotnet/dotnet /home/admin/rave-web/RaveBuilderWeb.dll --urls http://0.0.0.0:5081
Restart=always
RestartSec=10
User=admin

[Install]
WantedBy=multi-user.target
```

### Nginx 反向代理

```nginx
server {
    listen 443 ssl http2;
    server_name your-domain.com;

    ssl_certificate /etc/nginx/ssl/your-cert.pem;
    ssl_certificate_key /etc/nginx/ssl/your-key.key;

    location / {
        proxy_pass http://127.0.0.1:5081;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

## 数据文件说明

- `templates.json` - 文案模板，使用占位符标记可替换部分
- `lexicon.json` - 词库，按类别组织的词语集合
- `markov_model.json` - 预训练的马尔可夫链模型
- `sensitive_words.json` - 敏感词列表，用于过滤输出

## 开发说明

### 添加新模板

编辑 `Data/templates.json`，按照现有格式添加模板。占位符格式为 `{category}`，运行时会从词库中随机选取对应类别的词语替换。

### 扩展词库

编辑 `Data/lexicon.json`，在对应类别下添加新词语。

### 重新训练马尔可夫模型

```bash
cd Data
python train_markov.py
```

需要 Python 3.x 环境。

## 许可证

MIT License

## 致谢

感谢所有为"发疯文学"语料库贡献素材的网友们。
