using System.Text.Json;
using System.Text.RegularExpressions;

namespace RaveBuilder.Services;

/// <summary>
/// 语料分析器 - 从抽象文案中提取模式并增强词库
/// </summary>
public class CorpusAnalyzer
{
    private readonly string _lexiconPath = "Data/lexicon.json";

    // 常见的发疯文案句式模式
    private readonly List<Regex> _patterns = new()
    {
        new Regex(@"我笑(到|得)(.+)", RegexOptions.Compiled),
        new Regex(@"(.+)竟然(.+)", RegexOptions.Compiled),
        new Regex(@"万万没想到(.+)", RegexOptions.Compiled),
        new Regex(@"我不(.+)我(.+)", RegexOptions.Compiled),
        new Regex(@"你们(.+)我(.+)", RegexOptions.Compiled),
        new Regex(@"结果(.+)", RegexOptions.Compiled),
        new Regex(@"像(.+)一样", RegexOptions.Compiled),
        new Regex(@"放心吧(.+)", RegexOptions.Compiled),
    };

    /// <summary>
    /// 分析语料库并提取有用的词汇和短语
    /// </summary>
    public Dictionary<string, List<string>> AnalyzeCorpus(List<string> corpus)
    {
        var extracted = new Dictionary<string, List<string>>
        {
            { "subject", new List<string>() },
            { "emotion", new List<string>() },
            { "action", new List<string>() },
            { "metaphor", new List<string>() },
            { "reversal", new List<string>() },
            { "opener", new List<string>() },
            { "ending", new List<string>() }
        };

        foreach (var text in corpus)
        {
            if (string.IsNullOrWhiteSpace(text)) continue;

            // 提取开头词
            if (text.StartsWith("万万没想到") || text.StartsWith("我笑") ||
                text.StartsWith("我不") || text.StartsWith("你们"))
            {
                var opener = text.Substring(0, Math.Min(10, text.Length));
                if (!extracted["opener"].Contains(opener))
                    extracted["opener"].Add(opener);
            }

            // 提取"笑到"相关情绪表达
            var laughMatch = Regex.Match(text, @"笑(到|得)([^，。！？]+)");
            if (laughMatch.Success)
            {
                var emotion = "笑" + laughMatch.Groups[1].Value + laughMatch.Groups[2].Value;
                if (emotion.Length > 3 && emotion.Length < 30 && !extracted["emotion"].Contains(emotion))
                    extracted["emotion"].Add(emotion);
            }

            // 提取"像...一样"比喻
            var metaphorMatch = Regex.Match(text, @"像([^，。！？]+)");
            if (metaphorMatch.Success)
            {
                var metaphor = "像" + metaphorMatch.Groups[1].Value;
                if (metaphor.Length > 3 && metaphor.Length < 30 && !extracted["metaphor"].Contains(metaphor))
                    extracted["metaphor"].Add(metaphor);
            }

            // 提取"结果..."反转
            var reversalMatch = Regex.Match(text, @"结果([^，。！？]+)");
            if (reversalMatch.Success)
            {
                var reversal = "结果" + reversalMatch.Groups[1].Value;
                if (reversal.Length > 4 && reversal.Length < 30 && !extracted["reversal"].Contains(reversal))
                    extracted["reversal"].Add(reversal);
            }

            // 提取结尾（最后的感叹或短语）
            var endingMatch = Regex.Match(text, @"([哈]{4,}|绝了|服了|无语|离谱|太抽象了|我人傻了|我直接裂开|我麻了)");
            if (endingMatch.Success)
            {
                var ending = endingMatch.Groups[1].Value;
                if (!extracted["ending"].Contains(ending))
                    extracted["ending"].Add(ending);
            }
        }

        return extracted;
    }

    /// <summary>
    /// 将提取的词汇合并到现有词库
    /// </summary>
    public void MergeLexicon(Dictionary<string, List<string>> extracted)
    {
        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var json = File.ReadAllText(_lexiconPath);
            var lexicon = JsonSerializer.Deserialize<LexiconData>(json, options);

            if (lexicon?.Categories == null) return;

            foreach (var category in extracted)
            {
                if (lexicon.Categories.ContainsKey(category.Key))
                {
                    foreach (var word in category.Value)
                    {
                        if (!lexicon.Categories[category.Key].Contains(word))
                        {
                            lexicon.Categories[category.Key].Add(word);
                        }
                    }
                }
            }

            var outputJson = JsonSerializer.Serialize(lexicon, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_lexiconPath, outputJson);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error merging lexicon: {ex.Message}");
        }
    }

    private class LexiconData
    {
        public Dictionary<string, List<string>> Categories { get; set; } = new();
    }
}