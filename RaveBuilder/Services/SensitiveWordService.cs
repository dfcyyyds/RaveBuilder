using System.Text.Json;

namespace RaveBuilder.Services;

public class SensitiveWordConfig
{
    public Dictionary<string, List<string>> Categories { get; set; } = new();
    public string Replacement { get; set; } = "***";
    public bool EnableFilter { get; set; } = true;
}

public class SensitiveWordService
{
    private readonly List<string> _sensitiveWords;
    private readonly SensitiveWordConfig _config;

    public SensitiveWordService()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var json = File.ReadAllText("Data/sensitive_words.json");
        _config = JsonSerializer.Deserialize<SensitiveWordConfig>(json, options) ?? new SensitiveWordConfig();

        // 将所有分类的敏感词合并到一个列表
        _sensitiveWords = new List<string>();
        foreach (var category in _config.Categories.Values)
        {
            _sensitiveWords.AddRange(category);
        }
    }

    public bool IsFilterEnabled => _config.EnableFilter;

    public bool ContainsSensitiveWord(string text)
    {
        if (!_config.EnableFilter) return false;
        return _sensitiveWords.Any(word => text.Contains(word, StringComparison.OrdinalIgnoreCase));
    }

    public string FilterSensitiveWords(string text)
    {
        if (!_config.EnableFilter) return text;

        foreach (var word in _sensitiveWords)
        {
            text = text.Replace(word, _config.Replacement, StringComparison.OrdinalIgnoreCase);
        }
        return text;
    }

    public List<string> GetSensitiveWordsInText(string text)
    {
        return _sensitiveWords.Where(word =>
            text.Contains(word, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public Dictionary<string, int> GetCategoryStats()
    {
        return _config.Categories.ToDictionary(c => c.Key, c => c.Value.Count);
    }
}