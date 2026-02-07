using System.Text.Json;
using RaveBuilderWeb.Domain;

namespace RaveBuilderWeb.Services;

public class TemplateService
{
    private readonly List<Template> _templates;
    private readonly Random _random = Random.Shared;
    private static string? _dataPath;

    public static void SetDataPath(string path) => _dataPath = path;

    public TemplateService()
    {
        var dataPath = _dataPath ?? Path.Combine(AppContext.BaseDirectory, "Data");
        _templates = LoadTemplates(dataPath);
    }

    private List<Template> LoadTemplates(string dataPath)
    {
        var path = Path.Combine(dataPath, "templates.json");
        if (File.Exists(path))
        {
            try
            {
                var json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var templates = new List<Template>();

                // 模板文件是一个数组
                if (root.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in root.EnumerateArray())
                    {
                        var pattern = item.TryGetProperty("pattern", out var p) ? p.GetString() ?? "" : "";
                        if (!string.IsNullOrEmpty(pattern))
                        {
                            templates.Add(new Template
                            {
                                Pattern = pattern,
                                Category = "general",
                                Weight = 1.0
                            });
                        }
                    }
                }

                if (templates.Count > 0)
                    return templates;
            }
            catch { }
        }

        // 默认模板
        return GetDefaultTemplates();
    }

    private List<Template> GetDefaultTemplates()
    {
        return new List<Template>
        {
            new() { Pattern = "我{laugh_state}，{laugh_result}，{crazy_action}，{metaphor}，{ending}{punctuation}", Category = "laugh", Weight = 1.0 },
            new() { Pattern = "{opener_wonder}，我{situation}的时候，{laugh_result}，{reversal}，{ending}{punctuation}", Category = "wonder", Weight = 1.0 },
            new() { Pattern = "{opener_laugh}，我笑到{laugh_result}，{crazy_action}，{metaphor}，{ending}{punctuation}", Category = "laugh", Weight = 1.0 },
            new() { Pattern = "{person}问我为什么发疯，{reason}，你们不懂发疯的快乐，{ending}{punctuation}", Category = "question", Weight = 1.0 },
            new() { Pattern = "{opener_question}？{reason}，只有我这样的废物才有时间发疯，{ending}{punctuation}", Category = "question", Weight = 1.0 }
        };
    }

    public int TemplateCount => _templates.Count;

    public Template GetRandomTemplate()
    {
        if (_templates.Count == 0)
            return new Template { Pattern = "{opener_wonder}，{ending}{punctuation}", Category = "default", Weight = 1.0 };
        return _templates[_random.Next(_templates.Count)];
    }

    public Template GetTemplateAt(int index)
    {
        if (_templates.Count == 0)
            return new Template { Pattern = "{opener_wonder}，{ending}{punctuation}", Category = "default", Weight = 1.0 };

        index = Math.Abs(index) % _templates.Count;
        return _templates[index];
    }

    public Template GetRandomTemplateExcluding(HashSet<string> usedPatterns)
    {
        var available = _templates.Where(t => !usedPatterns.Contains(t.Pattern)).ToList();
        if (available.Count == 0)
            return GetRandomTemplate();
        return available[_random.Next(available.Count)];
    }
}
