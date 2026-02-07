using Microsoft.AspNetCore.Mvc;
using RaveBuilderWeb.Domain;
using RaveBuilderWeb.Services;

namespace RaveBuilderWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeneratorController : ControllerBase
{
    private readonly RaveGeneratorService _generator;

    public GeneratorController(RaveGeneratorService generator)
    {
        _generator = generator;
    }

    /// <summary>
    /// 生成单条发疯文案
    /// </summary>
    [HttpPost("single")]
    public ActionResult<GenerateResponse> GenerateSingle([FromBody] GenerateRequest request)
    {
        // 参数安全限制，防止异常输入导致内存占用过高
        var safeMinLength = Math.Clamp(request.MinLength, 20, 1000);
        var safeMaxLength = Math.Clamp(request.MaxLength, safeMinLength, 2000);

        var config = new GenerationConfig
        {
            CrazyLevel = request.CrazyLevel / 100.0,
            MinLength = safeMinLength,
            MaxLength = safeMaxLength,
            RepetitionRate = request.RepetitionRate / 100.0,
            UseMarkovChain = request.UseMarkovChain,
            UseHybridMode = request.UseHybridMode,
            EnableSensitiveFilter = request.EnableSensitiveFilter,
            DefaultTemplateCount = 2
        };

        var text = _generator.Generate(config);
        return Ok(new GenerateResponse { Text = text });
    }

    /// <summary>
    /// 批量生成发疯文案
    /// </summary>
    [HttpPost("batch")]
    public ActionResult<BatchGenerateResponse> GenerateBatch([FromBody] GenerateRequest request)
    {
        // 参数安全限制，防止异常输入导致内存占用过高
        var safeMinLength = Math.Clamp(request.MinLength, 20, 1000);
        var safeMaxLength = Math.Clamp(request.MaxLength, safeMinLength, 2000);
        var safeBatchSize = Math.Clamp(request.BatchSize > 0 ? request.BatchSize : 10, 1, 30);

        var config = new GenerationConfig
        {
            CrazyLevel = request.CrazyLevel / 100.0,
            MinLength = safeMinLength,
            MaxLength = safeMaxLength,
            RepetitionRate = request.RepetitionRate / 100.0,
            UseMarkovChain = request.UseMarkovChain,
            UseHybridMode = request.UseHybridMode,
            EnableSensitiveFilter = request.EnableSensitiveFilter,
            BatchSize = safeBatchSize,
            DefaultTemplateCount = 2
        };

        var texts = _generator.GenerateBatch(config);
        return Ok(new BatchGenerateResponse { Texts = texts });
    }

    /// <summary>
    /// 获取模型状态
    /// </summary>
    [HttpGet("status")]
    public ActionResult<StatusResponse> GetStatus()
    {
        return Ok(new StatusResponse
        {
            CorpusCount = _generator.GetCorpusCount(),
            ChainSize = _generator.GetChainSize(),
            TemplateCount = _generator.GetTemplateCount()
        });
    }
}

public class GenerateRequest
{
    public int CrazyLevel { get; set; } = 70;
    public int MinLength { get; set; } = 50;
    public int MaxLength { get; set; } = 200;
    public int RepetitionRate { get; set; } = 20;
    public bool UseMarkovChain { get; set; } = false;
    public bool UseHybridMode { get; set; } = true;
    public bool EnableSensitiveFilter { get; set; } = true;
    public int BatchSize { get; set; } = 5;
}

public class GenerateResponse
{
    public string Text { get; set; } = "";
}

public class BatchGenerateResponse
{
    public List<string> Texts { get; set; } = new();
}

public class StatusResponse
{
    public int CorpusCount { get; set; }
    public int ChainSize { get; set; }
    public int TemplateCount { get; set; }
}
