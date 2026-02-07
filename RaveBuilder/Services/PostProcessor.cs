using RaveBuilder.Domain;

namespace RaveBuilder.Services;

public class PostProcessor
{
    // 疯狂后缀词库
    private static readonly string[] CrazySuffixes = new[]
    {
        "哈哈哈哈哈！", "啊啊啊啊啊！", "呜呜呜呜呜！", "嘿嘿嘿嘿嘿！",
        "救命啊！", "我疯了！", "太离谱了！", "绝了绝了！",
        "笑死我了！", "我不行了！", "这也太好笑了！", "我要笑死了！",
        "😂😂😂", "🤣🤣🤣", "😭😭😭", "💀💀💀"
    };

    // 疯狂插入语
    private static readonly string[] CrazyInterjections = new[]
    {
        "不是，我真的笑死，", "我说实话，", "离谱的是，", "更疯的是，",
        "然后我就疯了，", "你猜怎么着，", "重点来了，", "笑点在于，",
        "我直接裂开，", "我当场去世，", "最绝的是，", "你敢信？"
    };

    // 疯狂扩展句
    private static readonly string[] CrazyExpansions = new[]
    {
        "我从来没有这么疯过，今天算是打开了新世界的大门。",
        "别人看我的眼神就像在看一个活的表情包。",
        "我笑到邻居以为我家在办丧事，过来上香。",
        "我发疯的样子简直可以申请非物质文化遗产。",
        "路人纷纷给我让路，生怕我疯劲上来咬人。",
        "我今天的笑声可能已经惊动了民政局。",
        "我的朋友圈已经变成了精神病院的观察日记。",
        "我发疯的时候简直是在用生命表演行为艺术。",
        "我觉得我今天可以去德云社应聘了，不用说话，光发疯就行。",
        "我疯起来自己都害怕，镜子都不敢照。",
        "我的室友已经在考虑要不要送我去医院了。",
        "我今天的精神状态可以用一个字形容：癫。",
        "我发现发疯真的可以治愈一切，除了发疯本身。",
        "我的大脑已经放弃思考，开始自由飞翔了。"
    };

    // 重复强调词
    private static readonly string[] RepetitionWords = new[]
    {
        "真的真的真的", "好笑好笑好笑", "太疯了太疯了", "离谱离谱离谱",
        "我哭了我哭了", "笑死笑死笑死", "救命救命救命", "不行不行不行"
    };

    public string Process(string text, GenerationConfig config)
    {
        var result = text;

        // 根据疯狂程度添加重复词
        if (Random.Shared.NextDouble() < config.RepetitionRate * config.CrazyLevel)
        {
            var repetition = RepetitionWords[Random.Shared.Next(RepetitionWords.Length)];
            result = InsertAtRandomPosition(result, repetition);
        }

        // 不再随意添加标点符号，保持文本自然

        return result;
    }

    /// <summary>
    /// 扩展文本以达到最小长度要求
    /// </summary>
    public string ExtendToMinLength(string text, int minLength, double crazyLevel)
    {
        var result = text;
        int attempts = 0;
        const int maxAttempts = 10;

        while (result.Length < minLength && attempts < maxAttempts)
        {
            attempts++;

            // 根据疯狂程度选择扩展方式
            var extendMethod = Random.Shared.NextDouble();

            if (extendMethod < 0.4)
            {
                // 添加疯狂扩展句
                var expansion = CrazyExpansions[Random.Shared.Next(CrazyExpansions.Length)];
                result += expansion;
            }
            else if (extendMethod < 0.7)
            {
                // 插入疯狂插入语并重复部分内容
                var interjection = CrazyInterjections[Random.Shared.Next(CrazyInterjections.Length)];
                result = InsertAtRandomPosition(result, interjection);
            }
            else if (extendMethod < 0.85)
            {
                // 添加重复强调
                var repetition = RepetitionWords[Random.Shared.Next(RepetitionWords.Length)];
                result += "，" + repetition + "！";
            }
            else
            {
                // 添加疯狂后缀
                var suffix = CrazySuffixes[Random.Shared.Next(CrazySuffixes.Length)];
                result += suffix;
            }
        }

        return result;
    }

    /// <summary>
    /// 截断文本以符合最大长度要求，尽量在标点处截断
    /// </summary>
    public string TruncateToMaxLength(string text, int maxLength)
    {
        if (text.Length <= maxLength)
        {
            return text;
        }

        // 尝试在标点处截断
        var punctuations = new[] { '。', '！', '？', '，', '；', '…' };
        var truncated = text.Substring(0, maxLength);

        // 从后往前找最近的标点
        for (int i = truncated.Length - 1; i >= truncated.Length / 2; i--)
        {
            if (punctuations.Contains(truncated[i]))
            {
                return truncated.Substring(0, i + 1);
            }
        }

        // 如果找不到合适的标点，直接截断并添加省略号
        return truncated.Substring(0, maxLength - 1) + "…";
    }

    /// <summary>
    /// 在随机位置插入文本（在标点后插入）
    /// </summary>
    private string InsertAtRandomPosition(string text, string insertion)
    {
        var punctuations = new[] { '，', '。', '！', '？', '；' };
        var positions = new List<int>();

        for (int i = 0; i < text.Length; i++)
        {
            if (punctuations.Contains(text[i]))
            {
                positions.Add(i + 1);
            }
        }

        if (positions.Count == 0)
        {
            return text + "，" + insertion;
        }

        var insertPos = positions[Random.Shared.Next(positions.Count)];
        return text.Substring(0, insertPos) + insertion + text.Substring(insertPos);
    }
}