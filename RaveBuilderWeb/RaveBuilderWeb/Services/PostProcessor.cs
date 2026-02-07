using System.Text;
using System.Text.RegularExpressions;
using RaveBuilderWeb.Domain;

namespace RaveBuilderWeb.Services;

public class PostProcessor
{
    private readonly Random _random = Random.Shared;

    // 更自然的标点符号
    private static readonly string[] NaturalPunctuation = { "！", "？", "~", "，" };
    // 只在高疯狂度时使用的强调标点
    private static readonly string[] CrazyPunctuation = { "！！", "！！！", "？？", "？！" };
    // 更自然的语气词
    private static readonly string[] NaturalFillers = { "啊", "呢", "吧", "嘛", "呀" };
    private static readonly string[] CrazyFillers = { "救命", "绝了", "麻了", "我裂开了" };
    // 连接词，用于提高逻辑自洽度
    private static readonly string[] Connectors = { "然后", "结果", "于是", "最后", "接着" };

    public string ExtendToMinLength(string text, int minLength, LexiconService lexicon)
    {
        if (text.Length >= minLength) return text;

        var sb = new StringBuilder(text);

        // 确保结尾有标点
        if (!EndsWithPunctuation(text))
            sb.Append("，");

        // 使用更自然的方式扩展
        while (sb.Length < minLength)
        {
            var connector = Connectors[_random.Next(Connectors.Length)];
            var ending = lexicon.GetRandom("ending");
            if (!string.IsNullOrEmpty(ending))
            {
                sb.Append(connector).Append(ending);
                if (sb.Length < minLength)
                    sb.Append("，");
            }
            else
            {
                var filler = NaturalFillers[_random.Next(NaturalFillers.Length)];
                sb.Append(filler);
                break;
            }
        }

        // 确保结尾是自然的标点
        if (!EndsWithPunctuation(sb.ToString()))
            sb.Append("！");

        return sb.ToString();
    }

    public string TruncateToMaxLength(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;

        var truncated = text[..maxLength];
        // 在自然断句处截断
        var lastPunct = truncated.LastIndexOfAny(['！', '？', '。', '，', '~', '；']);
        if (lastPunct > maxLength * 0.6)
            truncated = truncated[..(lastPunct + 1)];

        // 用自然的结尾替代
        if (!EndsWithPunctuation(truncated))
            truncated += "！";

        return truncated;
    }

    public string AddPunctuation(string text, double density)
    {
        // 不再随意添加标点，只清理和规范化现有标点
        return CleanupPunctuation(text);
    }

    public string EnhanceCraziness(string text, double level)
    {
        // 只在高疯狂度时才增强
        if (level <= 0.5) return CleanupPunctuation(text);

        var result = text;

        // 适度增强标点（只在结尾处）
        if (level > 0.7)
        {
            // 只对结尾的单个感叹号进行增强
            if (result.EndsWith("！") && !result.EndsWith("！！"))
                result = result[..^1] + "！！";
            else if (result.EndsWith("？") && !result.EndsWith("？？"))
                result = result[..^1] + "？？";
        }

        // 高疯狂度时在结尾添加语气词
        if (level > 0.8 && _random.NextDouble() < 0.3)
        {
            var filler = CrazyFillers[_random.Next(CrazyFillers.Length)];
            // 在最后一个标点前插入
            var lastPunct = result.LastIndexOfAny(['！', '？', '~']);
            if (lastPunct > 0)
            {
                result = result[..lastPunct] + "，" + filler + result[lastPunct..];
            }
        }

        return CleanupPunctuation(result);
    }

    public string ApplyRepetition(string text, double rate)
    {
        // 降低重复率阈值，避免过度重复
        if (rate <= 0.3 || text.Length < 20) return text;

        // 只对完整句子进行重复，而不是碎片
        var sentences = Regex.Split(text, @"(?<=[。！？])");
        if (sentences.Length < 2) return text;

        var sb = new StringBuilder();
        foreach (var sentence in sentences)
        {
            if (string.IsNullOrWhiteSpace(sentence)) continue;

            sb.Append(sentence);

            // 只有较短的句子才重复，且概率较低
            if (sentence.Length > 5 && sentence.Length < 15 && _random.NextDouble() < rate * 0.3)
            {
                sb.Append(sentence);
            }
        }

        return sb.ToString();
    }

    /// <summary>
    /// 清理标点符号，确保不会出现过多连续标点
    /// </summary>
    private string CleanupPunctuation(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        // 移除超过3个连续的感叹号或问号
        var result = Regex.Replace(text, @"！{4,}", "！！！");
        result = Regex.Replace(result, @"？{4,}", "？？？");

        // 移除连续的不同标点组合（如 ！？！？）
        result = Regex.Replace(result, @"[！？]{4,}", "！？");

        // 移除逗号后紧跟感叹号的情况
        result = Regex.Replace(result, @"，+[！？]", "！");

        // 移除多余的逗号
        result = Regex.Replace(result, @"，{2,}", "，");

        // 移除开头的标点
        result = Regex.Replace(result, @"^[，。！？~]+", "");

        return result;
    }

    private bool EndsWithPunctuation(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        return IsPunctuation(text[^1]);
    }

    private bool IsPunctuation(char c)
    {
        return c == '！' || c == '？' || c == '。' || c == '，' || c == '~' || c == '；' || c == '、';
    }
}
