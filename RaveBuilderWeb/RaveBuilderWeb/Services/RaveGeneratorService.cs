using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using RaveBuilderWeb.Domain;

namespace RaveBuilderWeb.Services;

public class RaveGeneratorService
{
    private readonly TemplateService _templateService;
    private readonly LexiconService _lexiconService;
    private readonly PostProcessor _postProcessor;
    private readonly MarkovChainService _markovService;
    private readonly List<string> _corpus = new();
    private const int MaxCorpusSize = 5000;
    private static string? _dataPath;

    // 使用加密级真随机数生成器
    private int GetSecureRandomInt(int maxValue)
    {
        if (maxValue <= 0) return 0;
        return RandomNumberGenerator.GetInt32(maxValue);
    }

    private double GetSecureRandomDouble()
    {
        return RandomNumberGenerator.GetInt32(int.MaxValue) / (double)int.MaxValue;
    }

    public static void SetDataPath(string path)
    {
        _dataPath = path;
        TemplateService.SetDataPath(path);
        LexiconService.SetDataPath(path);
        MarkovChainService.SetDataPath(path);
    }

    public RaveGeneratorService(
        TemplateService templateService,
        LexiconService lexiconService,
        PostProcessor postProcessor,
        MarkovChainService markovService)
    {
        _templateService = templateService;
        _lexiconService = lexiconService;
        _postProcessor = postProcessor;
        _markovService = markovService;
        LoadCorpus();
    }

    private void LoadCorpus()
    {
        var dataPath = _dataPath ?? Path.Combine(AppContext.BaseDirectory, "Data");

        // 加载抓取的语料
        var crawledPath = Path.Combine(dataPath, "crawled_data.json");
        if (File.Exists(crawledPath))
        {
            try
            {
                var json = File.ReadAllText(crawledPath);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("crawled_texts", out var textsElement))
                {
                    foreach (var item in textsElement.EnumerateArray())
                    {
                        var text = item.GetString();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            _corpus.Add(text);
                            if (_corpus.Count >= MaxCorpusSize)
                            {
                                return;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        // 加载扩展语料
        var extendedPath = Path.Combine(dataPath, "extended_corpus.json");
        if (File.Exists(extendedPath))
        {
            try
            {
                var json = File.ReadAllText(extendedPath);
                using var doc = JsonDocument.Parse(json);
                // 尝试多个可能的键名
                string[] keys = { "extended_abstract_texts", "corpus", "texts" };
                foreach (var key in keys)
                {
                    if (doc.RootElement.TryGetProperty(key, out var corpusElement))
                    {
                        foreach (var item in corpusElement.EnumerateArray())
                        {
                            var text = item.GetString();
                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                _corpus.Add(text);
                                if (_corpus.Count >= MaxCorpusSize)
                                {
                                    return;
                                }
                            }
                        }
                        break;
                    }
                }
            }
            catch { }
        }
    }

    public int GetCorpusCount() => _corpus.Count;
    public int GetChainSize() => _markovService.ChainSize;
    public int GetTemplateCount() => _templateService.TemplateCount;

    public string Generate(GenerationConfig config)
    {
        string result;
        var randomValue = GetSecureRandomDouble();

        if (config.UseMarkovChain && _markovService.ChainSize > 0)
        {
            // 变化长度，增加多样性
            var lengthVariation = GetSecureRandomInt(50) - 20;
            var length = config.MaxLength + lengthVariation;
            result = _markovService.Generate(Math.Max(50, length));
        }
        else if (config.UseHybridMode && _markovService.ChainSize > 0)
        {
            // 混合模式：动态调整马尔可夫链和模板的比例
            if (randomValue < 0.4)
            {
                // 40%：马尔可夫链为主
                result = _markovService.Generate(config.MaxLength * 2 / 3);
                result += GenerateFromTemplate(config);
            }
            else if (randomValue < 0.7)
            {
                // 30%：模板为主
                result = GenerateFromTemplate(config);
                result += _markovService.Generate(config.MaxLength / 3);
            }
            else
            {
                // 30%：交叉混合
                var template1 = GenerateFromTemplate(config);
                var markov = _markovService.Generate(config.MaxLength / 2);
                var template2 = GenerateFromTemplate(config);
                result = template1 + markov + template2;
            }
        }
        else
        {
            // 纯模板模式：变化模板数量
            var templateVariation = GetSecureRandomInt(3) - 1;
            var modifiedConfig = new GenerationConfig
            {
                CrazyLevel = config.CrazyLevel,
                MinLength = config.MinLength,
                MaxLength = config.MaxLength,
                RepetitionRate = config.RepetitionRate,
                UseMarkovChain = config.UseMarkovChain,
                UseHybridMode = config.UseHybridMode,
                EnableSensitiveFilter = config.EnableSensitiveFilter,
                BatchSize = config.BatchSize,
                DefaultTemplateCount = config.DefaultTemplateCount + templateVariation
            };
            result = GenerateFromTemplate(modifiedConfig);
        }

        // 后处理：增加随机变化
        var minLengthVar = GetSecureRandomInt(30) - 10;
        var crazyVar = (GetSecureRandomInt(15) - 5) / 100.0;
        var repVar = (GetSecureRandomInt(25) - 10) / 100.0;

        result = _postProcessor.ExtendToMinLength(result, config.MinLength + minLengthVar, _lexiconService);
        result = _postProcessor.TruncateToMaxLength(result, config.MaxLength);
        result = _postProcessor.EnhanceCraziness(result, config.CrazyLevel + crazyVar);
        result = _postProcessor.ApplyRepetition(result, config.RepetitionRate + repVar);

        return result;
    }

    private string GenerateFromTemplate(GenerationConfig config)
    {
        var sb = new StringBuilder();
        var usedTemplateIndices = new HashSet<int>(); // 记录已使用的模板索引
        var usedPatterns = new HashSet<string>();
        var templateCount = config.DefaultTemplateCount;
        var totalTemplates = _templateService.TemplateCount;

        for (int i = 0; i < templateCount; i++)
        {
            // 使用真随机选择模板
            int attempts = 0;
            int templateIndex;

            do
            {
                templateIndex = GetSecureRandomInt(totalTemplates);
                attempts++;
            } while (usedTemplateIndices.Contains(templateIndex) && attempts < 50 && usedTemplateIndices.Count < totalTemplates);

            usedTemplateIndices.Add(templateIndex);
            var template = _templateService.GetTemplateAt(templateIndex);

            var filled = FillTemplate(template.Pattern);
            sb.Append(filled);
        }

        return sb.ToString();
    }

    private string FillTemplate(string pattern)
    {
        // 使用正则表达式动态替换所有 {slot_name} 格式的槽位
        var result = Regex.Replace(pattern, @"\{(\w+)\}", match =>
        {
            var slotName = match.Groups[1].Value;
            var word = _lexiconService.GetRandom(slotName);
            return !string.IsNullOrEmpty(word) ? word : match.Value;
        });

        return result;
    }

    public List<string> GenerateBatch(GenerationConfig config)
    {
        var results = new List<string>();
        var usedTexts = new HashSet<string>();
        var usedStartPatterns = new HashSet<string>();

        for (int i = 0; i < config.BatchSize; i++)
        {
            // 为每次生成创建轻微变化的配置
            var variance = GetSecureRandomInt(30) - 15;
            var variedConfig = new GenerationConfig
            {
                CrazyLevel = Math.Clamp(config.CrazyLevel + variance / 100.0, 0.3, 1.0),
                RepetitionRate = Math.Clamp(config.RepetitionRate + (GetSecureRandomInt(30) - 15) / 100.0, 0.0, 0.8),
                MinLength = Math.Max(30, config.MinLength + GetSecureRandomInt(40) - 20),
                MaxLength = Math.Max(50, config.MaxLength + GetSecureRandomInt(60) - 30),
                UseMarkovChain = config.UseMarkovChain,
                UseHybridMode = config.UseHybridMode,
                EnableSensitiveFilter = config.EnableSensitiveFilter,
                BatchSize = config.BatchSize,
                DefaultTemplateCount = config.DefaultTemplateCount
            };

            var text = Generate(variedConfig);
            var startPattern = text.Length >= 15 ? text.Substring(0, 15) : text;

            // 更严格的去重：检查文本内容和开头模式
            var attempts = 0;
            while ((usedTexts.Contains(text) || usedStartPatterns.Contains(startPattern)) && attempts < 20)
            {
                text = Generate(variedConfig);
                startPattern = text.Length >= 15 ? text.Substring(0, 15) : text;
                attempts++;

                // 如果重试次数过多，增加更大的随机变化
                if (attempts > 10)
                {
                    variedConfig = new GenerationConfig
                    {
                        CrazyLevel = Math.Clamp(config.CrazyLevel + (GetSecureRandomInt(60) - 30) / 100.0, 0.3, 1.0),
                        RepetitionRate = variedConfig.RepetitionRate,
                        MinLength = variedConfig.MinLength,
                        MaxLength = variedConfig.MaxLength,
                        UseMarkovChain = config.UseMarkovChain,
                        UseHybridMode = config.UseHybridMode,
                        EnableSensitiveFilter = config.EnableSensitiveFilter,
                        BatchSize = config.BatchSize,
                        DefaultTemplateCount = config.DefaultTemplateCount + GetSecureRandomInt(3)
                    };
                }
            }

            usedTexts.Add(text);
            usedStartPatterns.Add(startPattern);
            results.Add(text);
        }

        return results;
    }
}
