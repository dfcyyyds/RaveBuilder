using RaveBuilder.Domain;
using System.Text.Json;

namespace RaveBuilder.Services;

public class TemplateService
{
    private readonly List<Template> _templates;

    public TemplateService()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var json = File.ReadAllText("Data/templates.json");
        _templates = JsonSerializer.Deserialize<List<Template>>(json, options) ?? new List<Template>();
    }

    public Template GetRandomTemplate()
    {
        return _templates[Random.Shared.Next(_templates.Count)];
    }

    public Template GetRandomTemplate(Random random)
    {
        return _templates[random.Next(_templates.Count)];
    }

    /// <summary>
    /// 获取一个随机模板，排除已使用的模板
    /// </summary>
    public Template GetRandomTemplateExcluding(HashSet<int> excludeHashes, Random random)
    {
        // 筛选未使用的模板
        var available = _templates.Where(t => !excludeHashes.Contains(t.GetHashCode())).ToList();

        if (available.Count == 0)
        {
            // 如果所有模板都用过了，返回任意一个
            return _templates[random.Next(_templates.Count)];
        }

        return available[random.Next(available.Count)];
    }

    public int GetTemplateCount() => _templates.Count;
}