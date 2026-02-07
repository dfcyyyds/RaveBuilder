#!/usr/bin/env python3
import json

# 读取现有的 crawled_data.json
with open('bin/Debug/net8.0/Data/crawled_data.json', 'r', encoding='utf-8') as f:
    crawled_data = json.load(f)

# 读取扩展语料库
with open('Data/extended_corpus.json', 'r', encoding='utf-8') as f:
    extended_data = json.load(f)

# 统计数据
original_count = len(crawled_data['crawled_texts'])
print(f'现有语料数量: {original_count}')
print(f'扩展语料数量: {len(extended_data["extended_abstract_texts"])}')

# 合并数据
crawled_data['crawled_texts'].extend(extended_data['extended_abstract_texts'])
new_count = len(crawled_data['crawled_texts'])

print(f'合并后总数量: {new_count}')

# 保存合并后的数据
with open('bin/Debug/net8.0/Data/crawled_data.json', 'w', encoding='utf-8') as f:
    json.dump(crawled_data, f, ensure_ascii=False, indent=2)

print('语料库合并完成！')