using RaveBuilder.Domain;
using System.Text.Json;

namespace RaveBuilder.Services;

public class LexiconService
{
    private readonly Lexicon _lexicon;

    public LexiconService()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var json = File.ReadAllText("Data/lexicon.json");
        _lexicon = JsonSerializer.Deserialize<Lexicon>(json, options) ?? new Lexicon();
    }

    public string GetRandomWord(string category)
    {
        if (_lexicon.Categories.TryGetValue(category, out var words) && words.Count > 0)
        {
            return words[Random.Shared.Next(words.Count)];
        }
        return "";
    }

    public string GetRandomWord(string category, Random random)
    {
        if (_lexicon.Categories.TryGetValue(category, out var words) && words.Count > 0)
        {
            return words[random.Next(words.Count)];
        }
        return "";
    }

    /// <summary>
    /// 获取该类别的所有词汇
    /// </summary>
    public List<string> GetAllWords(string category)
    {
        if (_lexicon.Categories.TryGetValue(category, out var words))
        {
            return words.ToList();
        }
        return new List<string>();
    }

    /// <summary>
    /// 获取所有类别名称
    /// </summary>
    public List<string> GetCategories()
    {
        return _lexicon.Categories.Keys.ToList();
    }
}