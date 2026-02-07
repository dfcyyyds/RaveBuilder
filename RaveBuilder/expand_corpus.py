#!/usr/bin/env python3
import json
import os
import random

BASE_DIR = os.path.dirname(os.path.abspath(__file__))
CORPUS_PATH = os.path.join(BASE_DIR, "bin/Debug/net8.0/Data/crawled_data.json")

print(f"使用语料路径: {CORPUS_PATH}")

if not os.path.exists(CORPUS_PATH):
    raise SystemExit("crawled_data.json 不存在，请先运行一次应用或爬取功能。")

with open(CORPUS_PATH, "r", encoding="utf-8") as f:
    data = json.load(f)

texts = data.get("crawled_texts", [])
original_count = len(texts)
print(f"当前语料数量: {original_count}")

TARGET = 300
if original_count >= TARGET:
    print("语料数量已达到或超过目标，无需扩展。")
    raise SystemExit(0)

subjects = [
    "我", "我室友", "隔壁老王", "楼下大爷", "同事", "舍友", "隔壁班同学", "网管", "辅导员", "路人甲",
    "我妈", "我爸", "外卖小哥", "快递员", "保安", "前台小姐姐", "程序员同事", "美术老师", "体育老师", "楼管"
]

scenes = [
    "今天在图书馆", "刚下班在地铁里", "排队打饭的时候", "熬夜写PPT的时候", "摸鱼刷手机的时候",
    "开会开到一半", "自习室里", "实验室通宵的时候", "等外卖的时候", "开黑排位的时候",
    "抢不到票的那一刻", "看绩点的那一秒", "抢红包失败之后", "电梯卡在两层之间的时候", "假装学习的时候",
    "和甲方开需求会的时候", "被老板@到群里的时候", "论文被拒稿的那天", "连续加班第七天的凌晨",
    "准备早睡结果刷到抽象视频的时候"
]

triggers = [
    "突然刷到一个抽象视频", "看到一条离谱评论", "听见隔壁放土味神曲", "看到工位对面的表情包",
    "想起自己发疯的聊天记录", "看到银行卡余额", "听见闹钟响的那一刻", "看到前任的朋友圈",
    "收到银行扣费短信", "打开课表发现早八",
    "看到工位上堆满的需求单", "看见领导凌晨一点还在回消息", "想起自己上周立的flag",
    "看到镜子里加班后的自己", "听到同事说'这个很简单'",
    "看到项目进度条卡在99%", "被提示密码错误三次", "被提示磁盘空间不足",
    "看到下载进度从99%跳回1%", "听见楼下装修的电钻声"
]

consequences = [
    "直接笑到在原地转圈圈", "当场精神分裂出三个小人格一起开会",
    "笑到连椅子都承受不住开始吱吱作响", "把桌子拍得咚咚响，隔壁以为地震了",
    "差点把电脑屏幕笑黑屏", "笑到饮料从鼻孔喷出来，旁边的人以为我中毒了",
    "笑到连五险一金都不香了", "当场决定申请精神文明建设示范户",
    "笑到键盘自动打出'哈哈哈哈'", "笑到验证码都看不清了",
    "感觉我的CPU直接超频到要冒烟", "笑到显卡风扇起飞，准备冲出机箱",
    "把严肃的会议室整成了脱口秀现场", "笑到连楼下的流浪猫都抬头看我",
    "一边笑一边开始反思自己为什么还在努力搬砖",
    "以为自己在开玩笑，其实生活在开我玩笑",
    "笑着笑着就悟了，这世界可能是个大型整活现场",
    "差点把辞职信当场打印出来再撕掉", "笑到灵魂出窍在天花板上看自己加班",
    "怀疑自己是被宇宙选中的情绪稳定测试员"
]

endings = [
    "，从此意识到上班只是物理上的存在。",
    "，那一刻我明白，打工人只能用发疯来保持清醒。",
    "，我决定以后按时睡觉，至少精神错乱要有规律。",
    "，结果笑着笑着就开始emo，这可能就是量子情绪叠加态。",
    "，我怀疑这是宇宙在用段子对我进行压力测试。",
    "，突然理解了为什么人类需要艺术，因为现实太需要抽象处理了。",
    "，那一瞬间我甚至想给生活点个赞，再拉黑它。",
    "，我的三观被重新安装了一遍，还顺带打了补丁。",
    "，意识到人类的精神世界已经严重超频，需要重启。",
    "，于是我给自己判了个精神假释，允许偶尔正常一次。"
]

existing_set = set(texts)

def build_sentence():
    s = random.choice(subjects)
    sc = random.choice(scenes)
    tr = random.choice(triggers)
    c = random.choice(consequences)
    e = random.choice(endings)
    return f"{s}{sc}{tr}{c}{e}"

attempts = 0
MAX_ATTEMPTS = 5000

while len(texts) < TARGET and attempts < MAX_ATTEMPTS:
    attempts += 1
    sent = build_sentence()
    if sent in existing_set:
        continue
    texts.append(sent)
    existing_set.add(sent)

print(f"扩展后语料数量: {len(texts)} (尝试生成 {attempts} 次)")

data["crawled_texts"] = texts
with open(CORPUS_PATH, "w", encoding="utf-8") as f:
    json.dump(data, f, ensure_ascii=False, indent=2)

print("已写回 crawled_data.json")
