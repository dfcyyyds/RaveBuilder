#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
马尔可夫链训练脚本 - 基于扩充的语料库训练
"""
import json
import random
from collections import defaultdict
from pathlib import Path

def train_markov_chain(corpus, state_size=3):
    """训练马尔可夫链模型
    
    Args:
        corpus: 文本语料列表
        state_size: 状态大小（使用多少个字符作为状态）
    
    Returns:
        dict: 状态转移字典
    """
    chain = defaultdict(list)
    
    for text in corpus:
        if len(text) < state_size + 1:
            continue
            
        # 使用滑动窗口构建状态转移
        for i in range(len(text) - state_size):
            state = text[i:i + state_size]
            next_char = text[i + state_size]
            chain[state].append(next_char)
    
    # 转换为普通字典
    return {k: v for k, v in chain.items()}

def main():
    data_dir = Path(__file__).parent
    
    # 读取语料
    print("读取语料库...")
    with open(data_dir / 'crawled_data.json', 'r', encoding='utf-8') as f:
        data = json.load(f)
        corpus = data.get('crawled_texts', [])
    
    print(f"语料库大小: {len(corpus)} 条")
    
    # 训练模型
    print("训练马尔可夫链模型...")
    model = train_markov_chain(corpus, state_size=3)
    
    print(f"模型大小: {len(model)} 个状态")
    
    # 保存模型
    output_path = data_dir / 'markov_model.json'
    print(f"保存模型到: {output_path}")
    with open(output_path, 'w', encoding='utf-8') as f:
        json.dump(model, f, ensure_ascii=False, indent=2)
    
    print("训练完成!")
    
    # 显示统计信息
    total_transitions = sum(len(v) for v in model.values())
    avg_transitions = total_transitions / len(model) if model else 0
    print(f"总转移数: {total_transitions}")
    print(f"平均每个状态的转移数: {avg_transitions:.2f}")

if __name__ == '__main__':
    main()
