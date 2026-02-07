using System.Text.Json;
using System.Security.Cryptography;
using RaveBuilderWeb.Domain;

namespace RaveBuilderWeb.Services;

public class LexiconService
{
    private readonly Dictionary<string, List<string>> _categories = new();
    private static string? _dataPath;

    public static void SetDataPath(string path) => _dataPath = path;

    public LexiconService()
    {
        var dataPath = _dataPath ?? Path.Combine(AppContext.BaseDirectory, "Data");
        LoadLexicon(dataPath);
    }

    private void LoadLexicon(string dataPath)
    {
        var path = Path.Combine(dataPath, "lexicon.json");
        if (File.Exists(path))
        {
            try
            {
                var json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                // 词库格式是 { "Categories": { "category_name": ["word1", "word2", ...] } }
                if (root.TryGetProperty("Categories", out var categoriesElement))
                {
                    foreach (var prop in categoriesElement.EnumerateObject())
                    {
                        var words = new List<string>();
                        foreach (var item in prop.Value.EnumerateArray())
                        {
                            var word = item.GetString();
                            if (!string.IsNullOrEmpty(word))
                                words.Add(word);
                        }
                        if (words.Count > 0)
                            _categories[prop.Name] = words;
                    }
                }
            }
            catch { }
        }

        // 如果没有加载到数据，使用默认值
        if (_categories.Count == 0)
            LoadDefaultLexicon();
    }

    private void LoadDefaultLexicon()
    {
        _categories["person"] = new List<string> { "我妈", "我爸", "邻居", "老板", "路人" };
        _categories["laugh_state"] = new List<string> { "笑没了", "笑飞了", "笑晕了", "笑傻了" };
        _categories["laugh_result"] = new List<string> { "把墙都锤烂了", "把隔壁狗都吓哭了", "脑花都笑散了" };
        _categories["crazy_action"] = new List<string> { "转了个360度", "原地蹦迪", "在地上打滚" };
        _categories["metaphor"] = new List<string> { "像个被狗追了三里地的老母鸡", "像被抓去做吮指原味鸡", "像个发疯的人" };
        _categories["reversal"] = new List<string> { "结果发现我只是在看抽象文案", "结果警察来了也跟着笑", "结果她比我还失望" };
        _categories["opener_wonder"] = new List<string> { "万万没想到", "谁能想到", "没想到啊没想到" };
        _categories["opener_question"] = new List<string> { "我不发疯我说什么", "你以为我想这样吗", "你问我为什么发疯" };
        _categories["opener_laugh"] = new List<string> { "我笑没了我笑飞了我笑晕了" };
        _categories["situation"] = new List<string> { "刷手机", "看段子", "发呆", "上班摸鱼" };
        _categories["reason"] = new List<string> { "因为正常人都在上班", "因为我太闲了", "因为发疯是我唯一的技能" };
        _categories["ending"] = new List<string> { "我真的会谢", "我服了", "太离谱了", "我整个人都不好了", "笑死我了" };
        _categories["punctuation"] = new List<string> { "！！！", "？？？", "！！！！！", "？？？！！！" };
    }

    public string GetRandom(string category)
    {
        if (_categories.TryGetValue(category, out var words) && words.Count > 0)
        {
            var index = RandomNumberGenerator.GetInt32(words.Count);
            return words[index];
        }

        // 返回空字符串如果类别不存在
        return "";
    }

    public int CategoryCount => _categories.Count;
    public int TotalWordCount => _categories.Values.Sum(l => l.Count);
}
