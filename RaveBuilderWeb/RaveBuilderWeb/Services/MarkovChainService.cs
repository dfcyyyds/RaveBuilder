using System.Text;
using System.Text.Json;

namespace RaveBuilderWeb.Services;

public class MarkovChainService
{
    private readonly Dictionary<string, List<string>> _chain = new();
    private readonly Random _random = Random.Shared;
    private readonly List<string> _startWords = new();
    private static string? _dataPath;

    public static void SetDataPath(string path) => _dataPath = path;

    public MarkovChainService()
    {
        var dataPath = _dataPath ?? Path.Combine(AppContext.BaseDirectory, "Data");
        LoadModel(dataPath);
    }

    public int ChainSize => _chain.Count;

    private void LoadModel(string dataPath)
    {
        var modelPath = Path.Combine(dataPath, "markov_model.json");
        if (!File.Exists(modelPath)) return;

        try
        {
            var json = File.ReadAllText(modelPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // 模型文件直接是字典格式（键是3个字符的状态，值是下一个字符的数组）
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in root.EnumerateObject())
                {
                    var nextWords = new List<string>();
                    foreach (var item in prop.Value.EnumerateArray())
                    {
                        var word = item.GetString();
                        if (!string.IsNullOrEmpty(word))
                            nextWords.Add(word);
                    }
                    if (nextWords.Count > 0)
                    {
                        _chain[prop.Name] = nextWords;
                        // 收集起始词（假设3个字符的状态可以作为起始）
                        if (_startWords.Count < 100)
                            _startWords.Add(prop.Name);
                    }
                }
            }
        }
        catch { }
    }

    public void Train(List<string> corpus)
    {
        _chain.Clear();
        _startWords.Clear();

        foreach (var text in corpus)
        {
            var chars = text.ToCharArray();
            if (chars.Length < 2) continue;

            _startWords.Add(chars[0].ToString());

            for (int i = 0; i < chars.Length - 1; i++)
            {
                var current = chars[i].ToString();
                var next = chars[i + 1].ToString();

                if (!_chain.ContainsKey(current))
                    _chain[current] = new List<string>();
                _chain[current].Add(next);
            }
        }
    }

    public string Generate(int maxLength = 100)
    {
        if (_chain.Count == 0 || _startWords.Count == 0)
            return "";

        var sb = new StringBuilder();
        // 随机选择不同的起始点，增加多样性
        var startIndex = _random.Next(_startWords.Count);
        var current = _startWords[startIndex];
        sb.Append(current);

        var temperature = 0.7 + _random.NextDouble() * 0.6; // 0.7-1.3的随机温度
        var consecutiveSameState = 0;

        for (int i = 0; i < maxLength; i++)
        {
            if (!_chain.TryGetValue(current, out var nextWords) || nextWords.Count == 0)
            {
                // 状态找不到时，有概率跳转到随机新状态而非停止
                if (_random.NextDouble() < 0.4 && _startWords.Count > 0)
                {
                    current = _startWords[_random.Next(_startWords.Count)];
                    sb.Append(current);
                    consecutiveSameState = 0;
                    continue;
                }

                // 尝试使用最后3个字符作为新状态
                if (sb.Length >= 3)
                {
                    current = sb.ToString()[(sb.Length - 3)..];
                    if (!_chain.TryGetValue(current, out nextWords) || nextWords.Count == 0)
                        break;
                }
                else
                    break;
            }

            // 使用温度参数控制选择的随机性
            string next;
            if (_random.NextDouble() < temperature && nextWords.Count > 1)
            {
                // 高温度：更随机的选择
                next = nextWords[_random.Next(nextWords.Count)];
            }
            else
            {
                // 低温度：倾向于选择不同的字符
                var lastChar = sb.Length > 0 ? sb[sb.Length - 1].ToString() : "";
                var differentWords = nextWords.Where(w => w != lastChar).ToList();
                next = differentWords.Count > 0
                    ? differentWords[_random.Next(differentWords.Count)]
                    : nextWords[_random.Next(nextWords.Count)];
            }

            sb.Append(next);

            // 更新当前状态
            var oldCurrent = current;
            if (sb.Length >= 3)
                current = sb.ToString()[(sb.Length - 3)..];

            // 检测是否陷入循环
            if (current == oldCurrent)
            {
                consecutiveSameState++;
                if (consecutiveSameState > 5 && _random.NextDouble() < 0.5)
                {
                    // 强制跳转到新状态
                    if (_startWords.Count > 0)
                    {
                        current = _startWords[_random.Next(_startWords.Count)];
                        consecutiveSameState = 0;
                    }
                }
            }
            else
            {
                consecutiveSameState = 0;
            }

            // 动态调整结束概率
            var endProbability = sb.Length < maxLength / 3 ? 0.05 :
                                sb.Length < maxLength / 2 ? 0.15 :
                                sb.Length < maxLength ? 0.3 : 0.6;

            if ((next == "。" || next == "！" || next == "？") &&
                sb.Length > 30 &&
                _random.NextDouble() < endProbability)
            {
                break;
            }
        }

        return sb.ToString();
    }
}
