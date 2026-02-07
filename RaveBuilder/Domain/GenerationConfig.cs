using System.Text.Json;

namespace RaveBuilder.Domain;

public class GenerationConfig
{
    public int Seed { get; set; } = 0;
    public double CrazyLevel { get; set; } = 0.7; // 0-1，越高越疯狂
    public int MinLength { get; set; } = 30;
    public int MaxLength { get; set; } = 150;
    public double RepetitionRate { get; set; } = 0.2;
    public bool UseMarkovChain { get; set; } = false;
    public bool UseHybridMode { get; set; } = false;
    public int MaxRetryAttempts { get; set; } = 5;
    public bool EnableSensitiveFilter { get; set; } = true;
    public int DefaultTemplateCount { get; set; } = 1;
    public int BatchSize { get; set; } = 5;

    private static GenerationConfig? _instance;

    public static GenerationConfig LoadFromFile(string path = "Data/generation_config.json")
    {
        if (_instance != null) return _instance;

        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var json = File.ReadAllText(path);
            _instance = JsonSerializer.Deserialize<GenerationConfig>(json, options) ?? new GenerationConfig();
        }
        catch
        {
            _instance = new GenerationConfig();
        }
        return _instance;
    }

    public void SaveToFile(string path = "Data/generation_config.json")
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(this, options);
        File.WriteAllText(path, json);
    }

    public static void Reset()
    {
        _instance = null;
    }
}