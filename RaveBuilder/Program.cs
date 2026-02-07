using System;
using System.Threading.Tasks;
using Avalonia;
using RaveBuilder.Domain;
using RaveBuilder.Services;

namespace RaveBuilder;

public class Program
{
    // Avalonia入口点
    [STAThread]
    public static void Main(string[] args)
    {
        // 检查是否为命令行模式
        if (args.Length > 0 && args[0] != "--gui")
        {
            RunConsoleMode(args).GetAwaiter().GetResult();
            return;
        }

        // GUI 模式
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Avalonia 配置
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    static async Task RunConsoleMode(string[] args)
    {
        // 从JSON加载配置
        var config = GenerationConfig.LoadFromFile();

        var templateService = new TemplateService();
        var lexiconService = new LexiconService();
        var postProcessor = new PostProcessor();
        var sensitiveWordService = new SensitiveWordService();
        var nlpService = new NlpService();
        var crawlerService = new CrawlerService();
        var markovService = new MarkovChainService(order: 3);
        var corpusAnalyzer = new CorpusAnalyzer();
        var generator = new Generator(templateService, lexiconService, postProcessor, sensitiveWordService, nlpService, markovService);

        // 显示敏感词过滤状态
        Console.WriteLine($"[配置] 敏感词过滤: {(sensitiveWordService.IsFilterEnabled ? "已启用" : "已禁用")}");
        var stats = sensitiveWordService.GetCategoryStats();
        Console.WriteLine($"[配置] 敏感词库: {string.Join(", ", stats.Select(s => $"{s.Key}({s.Value})"))}");
        Console.WriteLine();

        switch (args[0])
        {
            case "--crawl":
                if (args.Length > 1)
                {
                    string url = args[1];
                    Console.WriteLine($"正在从 {url} 爬取抽象文案...");
                    var texts = await crawlerService.CrawlRaveTextsAsync(url);
                    await crawlerService.SaveCrawledDataAsync(texts);
                    Console.WriteLine($"成功爬取并保存 {texts.Count} 条文案。");
                }
                else
                {
                    Console.WriteLine("用法: RaveBuilder --crawl <URL>");
                }
                break;

            case "--merge-corpus":
                Console.WriteLine("正在合并扩展语料库...");
                await crawlerService.MergeExtendedCorpusAsync();
                var mergedCorpus = await crawlerService.LoadCrawledDataAsync();
                Console.WriteLine($"语料库总计: {mergedCorpus.Count} 条文案");
                break;

            case "--train":
                Console.WriteLine("正在训练马尔可夫链模型...");
                var corpus = await crawlerService.LoadCrawledDataAsync();
                if (corpus.Count > 0)
                {
                    markovService.Train(corpus);
                    markovService.SaveModel();
                    Console.WriteLine($"马尔可夫链训练完成，词链大小: {markovService.GetChainSize()}");

                    var extracted = corpusAnalyzer.AnalyzeCorpus(corpus);
                    corpusAnalyzer.MergeLexicon(extracted);
                    Console.WriteLine("语料分析完成，词库已更新。");
                }
                else
                {
                    Console.WriteLine("没有找到语料数据，请先使用 --crawl 爬取文案。");
                }
                break;

            case "--markov":
                config.UseMarkovChain = true;
                var markovText = generator.Generate(config);
                Console.WriteLine(markovText);
                break;

            case "--hybrid":
                config.UseHybridMode = true;
                var hybridText = generator.GenerateHybrid(config);
                Console.WriteLine(hybridText);
                break;

            case "--batch":
                int count = args.Length > 1 && int.TryParse(args[1], out var c) ? c : config.BatchSize;
                Console.WriteLine($"生成 {count} 条抽象文案：");
                Console.WriteLine(new string('=', 50));
                for (int i = 0; i < count; i++)
                {
                    var batchConfig = GenerationConfig.LoadFromFile();
                    batchConfig.CrazyLevel = config.CrazyLevel + (Random.Shared.NextDouble() - 0.5) * 0.3;
                    var text = generator.Generate(batchConfig);
                    Console.WriteLine($"{i + 1}. {text}");
                    Console.WriteLine();
                }
                break;

            case "--config":
                PrintConfig(config);
                break;

            case "--generate":
                var raveText = generator.Generate(config);
                Console.WriteLine(raveText);
                break;

            case "--help":
            default:
                PrintHelp();
                break;
        }
    }

    static void PrintConfig(GenerationConfig config)
    {
        Console.WriteLine("当前配置 (Data/generation_config.json):");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"  Seed:              {config.Seed}");
        Console.WriteLine($"  CrazyLevel:        {config.CrazyLevel:F2}");
        Console.WriteLine($"  MinLength:         {config.MinLength}");
        Console.WriteLine($"  MaxLength:         {config.MaxLength}");
        Console.WriteLine($"  RepetitionRate:    {config.RepetitionRate:F2}");
        Console.WriteLine($"  UseMarkovChain:    {config.UseMarkovChain}");
        Console.WriteLine($"  UseHybridMode:     {config.UseHybridMode}");
        Console.WriteLine($"  MaxRetryAttempts:  {config.MaxRetryAttempts}");
        Console.WriteLine($"  EnableSensitiveFilter: {config.EnableSensitiveFilter}");
        Console.WriteLine($"  DefaultTemplateCount:  {config.DefaultTemplateCount}");
        Console.WriteLine($"  BatchSize:         {config.BatchSize}");
    }

    static void PrintHelp()
    {
        Console.WriteLine("发疯文学生成器 - 使用说明");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine("RaveBuilder              - 启动图形界面");
        Console.WriteLine("RaveBuilder --gui        - 启动图形界面");
        Console.WriteLine("RaveBuilder --generate   - 命令行生成一条文案");
        Console.WriteLine("RaveBuilder --crawl <URL>- 从URL爬取抽象文案");
        Console.WriteLine("RaveBuilder --merge-corpus - 合并扩展语料库");
        Console.WriteLine("RaveBuilder --train      - 训练马尔可夫模型");
        Console.WriteLine("RaveBuilder --markov     - 使用马尔可夫链生成文案");
        Console.WriteLine("RaveBuilder --hybrid     - 使用混合模式生成文案");
        Console.WriteLine("RaveBuilder --batch <N>  - 批量生成N条文案");
        Console.WriteLine("RaveBuilder --config     - 显示当前配置");
        Console.WriteLine("RaveBuilder --help       - 显示帮助");
        Console.WriteLine();
        Console.WriteLine("配置文件: Data/generation_config.json");
        Console.WriteLine("敏感词库: Data/sensitive_words.json");
        Console.WriteLine();
        Console.WriteLine("支持平台: Linux / Windows / macOS");
    }
}