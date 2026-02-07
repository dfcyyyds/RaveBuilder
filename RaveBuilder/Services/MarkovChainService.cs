using System.Text.Json;
using System.Text.RegularExpressions;

namespace RaveBuilder.Services;

/// <summary>
/// 马尔可夫链文本生成器 - 基于抽象文案学习语法模式
/// </summary>
public class MarkovChainService
{
    private readonly Dictionary<string, List<string>> _chain = new();
    private readonly int _order;
    private readonly Random _random = new();
    private readonly string _modelPath = "Data/markov_model.json";

    public MarkovChainService(int order = 2)
    {
        _order = order;
        EnsureDataDirectory();
        LoadModel();
    }

    /// <summary>
    /// 确保数据目录存在
    /// </summary>
    private void EnsureDataDirectory()
    {
        var dir = Path.GetDirectoryName(_modelPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }

    /// <summary>
    /// 从文本语料库中训练马尔可夫链
    /// </summary>
    public void Train(List<string> corpus)
    {
        // 清除旧数据后重新训练
        _chain.Clear();

        foreach (var text in corpus)
        {
            if (string.IsNullOrWhiteSpace(text)) continue;

            // 按字符分割（中文适合按字符）
            var chars = text.ToCharArray().Select(c => c.ToString()).ToList();

            if (chars.Count < _order + 1) continue;

            for (int i = 0; i <= chars.Count - _order - 1; i++)
            {
                var key = string.Join("", chars.Skip(i).Take(_order));
                var next = chars[i + _order];

                if (!_chain.ContainsKey(key))
                {
                    _chain[key] = new List<string>();
                }
                _chain[key].Add(next);
            }
        }

        Console.WriteLine($"马尔可夫链训练完成，词链大小: {_chain.Count}");
    }

    /// <summary>
    /// 增量训练 - 在现有模型基础上追加训练
    /// </summary>
    public void TrainIncremental(List<string> corpus)
    {
        foreach (var text in corpus)
        {
            if (string.IsNullOrWhiteSpace(text)) continue;

            var chars = text.ToCharArray().Select(c => c.ToString()).ToList();

            if (chars.Count < _order + 1) continue;

            for (int i = 0; i <= chars.Count - _order - 1; i++)
            {
                var key = string.Join("", chars.Skip(i).Take(_order));
                var next = chars[i + _order];

                if (!_chain.ContainsKey(key))
                {
                    _chain[key] = new List<string>();
                }
                _chain[key].Add(next);
            }
        }

        Console.WriteLine($"增量训练完成，词链大小: {_chain.Count}");
    }

    /// <summary>
    /// 基于马尔可夫链生成文本
    /// </summary>
    public string Generate(int maxLength = 100)
    {
        if (_chain.Count == 0)
        {
            return "";
        }

        // 随机选择一个起始键
        var keys = _chain.Keys.ToList();
        var currentKey = keys[_random.Next(keys.Count)];
        var result = currentKey;

        for (int i = 0; i < maxLength - _order; i++)
        {
            if (!_chain.ContainsKey(currentKey))
            {
                break;
            }

            var possibilities = _chain[currentKey];
            var nextChar = possibilities[_random.Next(possibilities.Count)];
            result += nextChar;

            // 更新当前键
            currentKey = result.Substring(result.Length - _order, _order);

            // 如果遇到结束标点，有概率停止
            if ("。！？".Contains(nextChar) && _random.NextDouble() > 0.3)
            {
                break;
            }
        }

        return result;
    }

    /// <summary>
    /// 从种子文本开始生成
    /// </summary>
    public string GenerateFromSeed(string seed, int maxLength = 100)
    {
        if (seed.Length < _order)
        {
            return Generate(maxLength);
        }

        var currentKey = seed.Substring(seed.Length - _order, _order);
        var result = seed;

        for (int i = 0; i < maxLength; i++)
        {
            if (!_chain.ContainsKey(currentKey))
            {
                break;
            }

            var possibilities = _chain[currentKey];
            var nextChar = possibilities[_random.Next(possibilities.Count)];
            result += nextChar;

            currentKey = result.Substring(result.Length - _order, _order);

            if ("。！？".Contains(nextChar) && _random.NextDouble() > 0.3)
            {
                break;
            }
        }

        return result;
    }

    /// <summary>
    /// 保存训练好的模型
    /// </summary>
    public void SaveModel()
    {
        var json = JsonSerializer.Serialize(_chain, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_modelPath, json);
    }

    /// <summary>
    /// 加载已保存的模型
    /// </summary>
    public void LoadModel()
    {
        if (File.Exists(_modelPath))
        {
            try
            {
                var json = File.ReadAllText(_modelPath);
                var loaded = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json);
                if (loaded != null)
                {
                    foreach (var kvp in loaded)
                    {
                        _chain[kvp.Key] = kvp.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading model: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 获取模型状态
    /// </summary>
    public int GetChainSize() => _chain.Count;
}