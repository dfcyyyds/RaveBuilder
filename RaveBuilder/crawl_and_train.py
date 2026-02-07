#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
抽象发疯文案爬取和训练脚本
从网页链接爬取语料，扩充语料库并重新训练模型
"""

import sys
import subprocess
import json
import os
from urllib.parse import urlparse

def main():
    if len(sys.argv) < 2:
        print("用法: python3 crawl_and_train.py <网页链接>")
        print("示例: python3 crawl_and_train.py https://tieba.baidu.com/p/123456")
        return
    
    url = sys.argv[1]
    print(f"开始从网页爬取抽象发疯文案: {url}")
    
    # 验证URL格式
    try:
        parsed = urlparse(url)
        if not all([parsed.scheme, parsed.netloc]):
            print("错误: 无效的网页链接格式")
            return
    except Exception as e:
        print(f"错误: URL解析失败: {e}")
        return
    
    # 切换到RaveBuilder目录
    os.chdir("/home/zby/CsharpSpace/RaveBuilder")
    
    # 步骤1: 使用.NET应用爬取语料
    print("=== 步骤1: 爬取语料 ===")
    try:
        result = subprocess.run([
            "dotnet", "run", "--", "--crawl", url
        ], capture_output=True, text=True, cwd=".", timeout=120)
        
        print("爬取输出:")
        print(result.stdout)
        if result.stderr:
            print("错误信息:")
            print(result.stderr)
            
        if result.returncode != 0:
            print(f"爬取失败，退出代码: {result.returncode}")
            return
            
    except subprocess.TimeoutExpired:
        print("错误: 爬取超时")
        return
    except Exception as e:
        print(f"错误: 爬取过程异常: {e}")
        return
    
    # 步骤2: 检查语料数量
    print("\n=== 步骤2: 检查语料 ===")
    try:
        data_file = "Data/crawled_data.json"
        if os.path.exists(data_file):
            with open(data_file, 'r', encoding='utf-8') as f:
                data = json.load(f)
                corpus_count = len(data.get('crawled_texts', []))
                print(f"当前语料库包含 {corpus_count} 条语料")
                
                if corpus_count < 10:
                    print("警告: 语料数量太少，可能需要更多数据")
        else:
            print("错误: 未找到语料文件")
            return
    except Exception as e:
        print(f"错误: 检查语料失败: {e}")
        return
    
    # 步骤3: 重新训练马尔可夫模型
    print("\n=== 步骤3: 训练模型 ===")
    try:
        result = subprocess.run([
            "dotnet", "run", "--", "--train"
        ], capture_output=True, text=True, cwd=".", timeout=180)
        
        print("训练输出:")
        print(result.stdout)
        if result.stderr:
            print("错误信息:")
            print(result.stderr)
            
        if result.returncode != 0:
            print(f"训练失败，退出代码: {result.returncode}")
            return
            
    except subprocess.TimeoutExpired:
        print("错误: 训练超时")
        return
    except Exception as e:
        print(f"错误: 训练过程异常: {e}")
        return
    
    # 步骤4: 验证模型
    print("\n=== 步骤4: 验证模型 ===")
    try:
        model_file = "Data/markov_model.json"
        if os.path.exists(model_file):
            with open(model_file, 'r', encoding='utf-8') as f:
                model = json.load(f)
                chain_size = len(model)
                print(f"马尔可夫链模型包含 {chain_size} 个状态")
                
                if chain_size < 100:
                    print("警告: 模型规模较小，生成效果可能有限")
                elif chain_size > 2000:
                    print("优秀: 模型规模较大，应该有不错的生成效果")
        else:
            print("错误: 未找到模型文件")
            return
    except Exception as e:
        print(f"错误: 验证模型失败: {e}")
        return
    
    # 步骤5: 测试生成
    print("\n=== 步骤5: 测试生成 ===")
    try:
        result = subprocess.run([
            "dotnet", "run", "--", "--generate", "3"
        ], capture_output=True, text=True, cwd=".", timeout=30)
        
        print("生成测试:")
        print(result.stdout)
        
        if result.returncode != 0:
            print(f"生成测试失败，退出代码: {result.returncode}")
        else:
            print("✅ 训练完成！新模型可以正常生成文案")
            
    except Exception as e:
        print(f"错误: 生成测试失败: {e}")
    
    print(f"\n🎉 任务完成！已从 {url} 爬取语料并重新训练模型")
    print("您可以运行桌面应用或Web服务来体验新的生成效果")

if __name__ == "__main__":
    main()