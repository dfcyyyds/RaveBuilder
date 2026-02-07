using RaveBuilder.Domain;

namespace RaveBuilder.Services;

public class RaveGeneratorService
{
    private readonly Generator _generator;
    private readonly CrawlerService _crawlerService;
    private readonly MarkovChainService _markovService;
    private readonly CorpusAnalyzer _corpusAnalyzer;
    private readonly SensitiveWordService _sensitiveWordService;

    public RaveGeneratorService(
        Generator generator,
        CrawlerService crawlerService,
        MarkovChainService markovService,
        CorpusAnalyzer corpusAnalyzer,
        SensitiveWordService sensitiveWordService)
    {
        _generator = generator;
        _crawlerService = crawlerService;
        _markovService = markovService;
        _corpusAnalyzer = corpusAnalyzer;
        _sensitiveWordService = sensitiveWordService;
    }

    public Task<GenerationConfig> LoadConfigAsync()
    {
        GenerationConfig.Reset();
        return Task.FromResult(GenerationConfig.LoadFromFile());
    }

    public Task SaveConfigAsync(GenerationConfig config)
    {
        config.SaveToFile();
        return Task.CompletedTask;
    }

    public Task<string> GenerateAsync(GenerationConfig config)
    {
        return Task.Run(() =>
        {
            if (config.UseHybridMode)
            {
                return _generator.GenerateHybrid(config);
            }
            return _generator.Generate(config);
        });
    }

    public Task<List<string>> GenerateBatchAsync(GenerationConfig config, int count)
    {
        return Task.Run(() =>
        {
            var results = new List<string>();
            for (int i = 0; i < count; i++)
            {
                var text = config.UseHybridMode
                    ? _generator.GenerateHybrid(config)
                    : _generator.Generate(config);
                results.Add(text);
            }
            return results;
        });
    }

    public async Task<(bool Success, string Message)> TrainModelAsync()
    {
        var corpus = await _crawlerService.LoadCrawledDataAsync();
        if (corpus.Count == 0)
        {
            return (false, "没有找到语料数据，请先爬取文案。");
        }

        _markovService.Train(corpus);
        _markovService.SaveModel();

        var extracted = _corpusAnalyzer.AnalyzeCorpus(corpus);
        _corpusAnalyzer.MergeLexicon(extracted);

        return (true, $"训练完成！已处理 {corpus.Count} 条语料，词链大小: {_markovService.GetChainSize()}");
    }

    public async Task<(bool Success, string Message)> CrawlAsync(string url)
    {
        try
        {
            var texts = await _crawlerService.CrawlRaveTextsAsync(url);
            if (texts.Count == 0)
            {
                return (false, "未能从该URL爬取到任何文案。");
            }

            await _crawlerService.SaveCrawledDataAsync(texts);
            return (true, $"成功爬取 {texts.Count} 条文案！");
        }
        catch (Exception ex)
        {
            return (false, $"爬取失败: {ex.Message}");
        }
    }

    public async Task<ModelStats> GetStatsAsync()
    {
        var corpus = await _crawlerService.LoadCrawledDataAsync();
        var sensitiveStats = _sensitiveWordService.GetCategoryStats();

        return new ModelStats
        {
            CorpusCount = corpus.Count,
            ChainSize = _markovService.GetChainSize(),
            SensitiveWordCount = sensitiveStats.Values.Sum()
        };
    }

    public async Task<List<string>> GetCorpusPreviewAsync(int count)
    {
        var corpus = await _crawlerService.LoadCrawledDataAsync();
        return corpus.Take(count).ToList();
    }
}

public class ModelStats
{
    public int CorpusCount { get; set; }
    public int ChainSize { get; set; }
    public int SensitiveWordCount { get; set; }
}
