#!/usr/bin/env python3
import json
import subprocess
import os

# 切换到应用目录
os.chdir("/home/zby/CsharpSpace/RaveBuilder/bin/Debug/net8.0")

# 运行训练命令
print("正在重新训练马尔可夫链模型...")
result = subprocess.run(["dotnet", "RaveBuilder.dll", "--train"], capture_output=True, text=True)

print("STDOUT:", result.stdout)
print("STDERR:", result.stderr)
print("Return code:", result.returncode)

# 检查模型文件
model_path = "Data/markov_model.json"
if os.path.exists(model_path):
    with open(model_path, 'r', encoding='utf-8') as f:
        model = json.load(f)
    print(f"模型训练完成！包含 {len(model)} 个词链")
else:
    print("模型文件不存在")