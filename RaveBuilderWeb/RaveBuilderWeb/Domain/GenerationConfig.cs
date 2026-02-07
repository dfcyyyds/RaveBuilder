namespace RaveBuilderWeb.Domain;

public class GenerationConfig
{
    /// <summary>
    /// 疯狂程度 (0.0 - 1.0)
    /// </summary>
    public double CrazyLevel { get; set; } = 0.7;

    /// <summary>
    /// 最小长度
    /// </summary>
    public int MinLength { get; set; } = 50;

    /// <summary>
    /// 最大长度
    /// </summary>
    public int MaxLength { get; set; } = 200;

    /// <summary>
    /// 重复率 (0.0 - 1.0)
    /// </summary>
    public double RepetitionRate { get; set; } = 0.2;

    /// <summary>
    /// 是否使用马尔可夫链
    /// </summary>
    public bool UseMarkovChain { get; set; } = false;

    /// <summary>
    /// 是否使用混合模式
    /// </summary>
    public bool UseHybridMode { get; set; } = true;

    /// <summary>
    /// 是否启用敏感词过滤
    /// </summary>
    public bool EnableSensitiveFilter { get; set; } = true;

    /// <summary>
    /// 随机种子 (0 表示随机)
    /// </summary>
    public int Seed { get; set; } = 0;

    /// <summary>
    /// 默认模板数量
    /// </summary>
    public int DefaultTemplateCount { get; set; } = 2;

    /// <summary>
    /// 批量生成数量
    /// </summary>
    public int BatchSize { get; set; } = 5;
}
