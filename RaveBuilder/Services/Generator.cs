using RaveBuilder.Domain;

namespace RaveBuilder.Services;

public class Generator
{
    private readonly TemplateService _templateService;
    private readonly LexiconService _lexiconService;
    private readonly PostProcessor _postProcessor;
    private readonly SensitiveWordService _sensitiveWordService;
    private readonly NlpService _nlpService;
    private readonly MarkovChainService? _markovService;
    private Random _random = Random.Shared;

    // 用于追踪生成历史，避免重复
    private readonly HashSet<int> _recentTemplateHashes = new();
    private readonly Queue<string> _recentPhrases = new();
    private const int MaxRecentPhrases = 20;

    public Generator(TemplateService templateService, LexiconService lexiconService, PostProcessor postProcessor, SensitiveWordService sensitiveWordService, NlpService nlpService, MarkovChainService? markovService = null)
    {
        _templateService = templateService;
        _lexiconService = lexiconService;
        _postProcessor = postProcessor;
        _sensitiveWordService = sensitiveWordService;
        _nlpService = nlpService;
        _markovService = markovService;
    }

    /// <summary>
    /// 设置随机种子，用于可重复生成
    /// </summary>
    public void SetSeed(int seed)
    {
        if (seed > 0)
        {
            _random = new Random(seed);
        }
        else
        {
            _random = Random.Shared;
        }
    }

    public string Generate(GenerationConfig config)
    {
        // 应用随机种子
        SetSeed(config.Seed);

        string result;

        // 根据配置决定使用模板生成还是马尔可夫链生成
        if (config.UseMarkovChain && _markovService != null && _markovService.GetChainSize() > 0)
        {
            result = GenerateWithMarkov(config);
        }
        else
        {
            result = GenerateWithTemplate(config);
        }

        // 长度调整：扩展到最小长度
        if (result.Length < config.MinLength)
        {
            result = _postProcessor.ExtendToMinLength(result, config.MinLength, config.CrazyLevel);
        }

        // 长度调整：截断到最大长度
        if (result.Length > config.MaxLength)
        {
            result = _postProcessor.TruncateToMaxLength(result, config.MaxLength);
        }

        // 敏感词过滤
        if (config.EnableSensitiveFilter && _sensitiveWordService.ContainsSensitiveWord(result))
        {
            result = _sensitiveWordService.FilterSensitiveWords(result);
        }

        return result;
    }

    private string GenerateWithTemplate(GenerationConfig config)
    {
        string result;
        int attempts = 0;
        do
        {
            // 根据目标长度决定使用多少个模板，结合 DefaultTemplateCount 配置
            int baseCount = Math.Max(config.DefaultTemplateCount, 1);
            int templateCount = CalculateTemplateCount(config.MinLength, config.MaxLength, baseCount);
            var segments = new List<string>();
            var usedTemplateIds = new HashSet<int>(); // 避免同一次生成使用相同模板

            for (int t = 0; t < templateCount; t++)
            {
                // 获取不重复的模板
                var template = _templateService.GetRandomTemplateExcluding(usedTemplateIds, _random);
                usedTemplateIds.Add(template.GetHashCode());

                var segment = template.Pattern;

                // 使用HashSet跟踪已替换的槽位，避免重复替换相同槽位时使用相同词汇
                var usedWords = new Dictionary<string, HashSet<string>>();

                // 同时检查最近使用过的短语
                foreach (var recentPhrase in _recentPhrases)
                {
                    // 将最近使用的短语按类别归类以避免重复
                }

                foreach (var slot in template.Slots)
                {
                    if (!usedWords.ContainsKey(slot))
                    {
                        usedWords[slot] = new HashSet<string>();
                    }

                    string word;
                    int wordAttempts = 0;
                    do
                    {
                        word = _lexiconService.GetRandomWord(slot, _random);
                        wordAttempts++;
                    } while ((usedWords[slot].Contains(word) || _recentPhrases.Contains(word)) && wordAttempts < 10);

                    usedWords[slot].Add(word);

                    // 记录到最近使用的短语中
                    TrackRecentPhrase(word);

                    // 只替换第一个匹配的槽位
                    var placeholder = $"{{{slot}}}";
                    var index = segment.IndexOf(placeholder);
                    if (index >= 0)
                    {
                        segment = segment.Substring(0, index) + word + segment.Substring(index + placeholder.Length);
                    }
                }

                segments.Add(segment);
            }

            // 合并多个模板生成的段落，添加连接词使其更自然
            result = JoinSegmentsNaturally(segments);

            result = _postProcessor.Process(result, config);
            result = _nlpService.ImproveGrammar(result);

            // 检查并移除重复内容
            result = RemoveDuplicatePhrases(result);

            attempts++;
        } while (!_nlpService.IsGrammaticallyCorrect(result) && attempts < config.MaxRetryAttempts);

        return result;
    }

    /// <summary>
    /// 追踪最近使用的短语以避免重复
    /// </summary>
    private void TrackRecentPhrase(string phrase)
    {
        if (_recentPhrases.Count >= MaxRecentPhrases)
        {
            _recentPhrases.Dequeue();
        }
        _recentPhrases.Enqueue(phrase);
    }

    /// <summary>
    /// 自然地连接多个段落
    /// </summary>
    private string JoinSegmentsNaturally(List<string> segments)
    {
        if (segments.Count <= 1)
        {
            return string.Join("", segments);
        }

        var connectors = new[] { "", "然后，", "接着，", "后来，", "说真的，", "不仅如此，" };
        var result = segments[0];

        for (int i = 1; i < segments.Count; i++)
        {
            // 有概率添加连接词
            if (_random.NextDouble() > 0.5)
            {
                var connector = connectors[_random.Next(connectors.Length)];
                result += connector;
            }
            result += segments[i];
        }

        return result;
    }

    /// <summary>
    /// 移除文本中的重复短语
    /// </summary>
    private string RemoveDuplicatePhrases(string text)
    {
        // 检测并移除连续重复的句子
        var sentences = text.Split(new[] { '。', '！', '？' }, StringSplitOptions.RemoveEmptyEntries);
        var uniqueSentences = new List<string>();
        var seenSentences = new HashSet<string>();

        foreach (var sentence in sentences)
        {
            var trimmed = sentence.Trim();
            if (!string.IsNullOrEmpty(trimmed) && !seenSentences.Contains(trimmed))
            {
                seenSentences.Add(trimmed);
                uniqueSentences.Add(trimmed);
            }
        }

        if (uniqueSentences.Count == 0) return text;

        // 重新组合，添加标点
        var result = string.Join("，", uniqueSentences);
        if (!result.EndsWith("！") && !result.EndsWith("？") && !result.EndsWith("。"))
        {
            result += "！";
        }

        return result;
    }

    /// <summary>
    /// 根据目标长度计算需要使用的模板数量
    /// </summary>
    private int CalculateTemplateCount(int minLength, int maxLength, int baseCount = 1)
    {
        int targetLength = (minLength + maxLength) / 2;

        // 每个模板大约产生30-50个字符
        const int avgTemplateLength = 40;
        int count = Math.Max(baseCount, targetLength / avgTemplateLength);

        // 添加一些随机性
        if (_random.NextDouble() > 0.5 && count < 6)
        {
            count++;
        }

        return Math.Min(count, 6); // 最多使用6个模板
    }

    private string GenerateWithMarkov(GenerationConfig config)
    {
        // 使用随机开头词作为种子
        var seed = _lexiconService.GetRandomWord("opener");

        // 根据目标长度调整生成的token数量
        int targetLength = (config.MinLength + config.MaxLength) / 2;
        int tokenCount = Math.Max(20, (int)(targetLength * 0.8 + config.CrazyLevel * 50));

        var result = _markovService!.GenerateFromSeed(seed, tokenCount);

        result = _postProcessor.Process(result, config);
        result = _nlpService.ImproveGrammar(result);

        return result;
    }

    public string GenerateHybrid(GenerationConfig config)
    {
        // 混合模式：模板骨架 + 马尔可夫细节
        int templateCount = CalculateTemplateCount(config.MinLength, config.MaxLength);
        var segments = new List<string>();

        for (int t = 0; t < templateCount; t++)
        {
            var template = _templateService.GetRandomTemplate();
            var segment = template.Pattern;

            foreach (var slot in template.Slots)
            {
                string word;

                // 对于某些槽位，尝试使用马尔可夫生成更自然的短语
                if (_markovService != null && _markovService.GetChainSize() > 0 &&
                    (slot == "emotion" || slot == "action") && Random.Shared.NextDouble() > 0.5)
                {
                    var seedWord = _lexiconService.GetRandomWord(slot);
                    word = _markovService.GenerateFromSeed(seedWord, 15);
                    // 截取到第一个标点
                    var punctIndex = word.IndexOfAny(new[] { '，', '。', '！', '？' });
                    if (punctIndex > 0)
                    {
                        word = word.Substring(0, punctIndex);
                    }
                }
                else
                {
                    word = _lexiconService.GetRandomWord(slot);
                }

                var placeholder = $"{{{slot}}}";
                var index = segment.IndexOf(placeholder);
                if (index >= 0)
                {
                    segment = segment.Substring(0, index) + word + segment.Substring(index + placeholder.Length);
                }
            }

            segments.Add(segment);
        }

        var result = string.Join("", segments);

        result = _postProcessor.Process(result, config);
        result = _nlpService.ImproveGrammar(result);

        // 长度调整
        if (result.Length < config.MinLength)
        {
            result = _postProcessor.ExtendToMinLength(result, config.MinLength, config.CrazyLevel);
        }
        if (result.Length > config.MaxLength)
        {
            result = _postProcessor.TruncateToMaxLength(result, config.MaxLength);
        }

        if (config.EnableSensitiveFilter && _sensitiveWordService.ContainsSensitiveWord(result))
        {
            result = _sensitiveWordService.FilterSensitiveWords(result);
        }

        return result;
    }
}