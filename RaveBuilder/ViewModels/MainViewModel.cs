using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using RaveBuilder.Domain;
using RaveBuilder.Services;

namespace RaveBuilder.ViewModels;

// 简单的命令实现
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) => _execute();
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;

    public RelayCommand(Action<T?> execute)
    {
        _execute = execute;
    }

    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute((T?)parameter);
}

public class MainViewModel : INotifyPropertyChanged
{
    private readonly Generator _generator;
    private readonly CrawlerService _crawlerService;
    private readonly MarkovChainService _markovService;
    private readonly CorpusAnalyzer _corpusAnalyzer;
    private readonly SensitiveWordService _sensitiveWordService;
    private GenerationConfig _config;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public MainViewModel()
    {
        // 初始化服务
        var templateService = new TemplateService();
        var lexiconService = new LexiconService();
        var postProcessor = new PostProcessor();
        _sensitiveWordService = new SensitiveWordService();
        var nlpService = new NlpService();
        _crawlerService = new CrawlerService();
        _markovService = new MarkovChainService(order: 3);
        _corpusAnalyzer = new CorpusAnalyzer();
        _generator = new Generator(templateService, lexiconService, postProcessor, _sensitiveWordService, nlpService, _markovService);

        // 加载配置
        _config = GenerationConfig.LoadFromFile();

        // 初始化集合
        GeneratedTexts = new ObservableCollection<string>();
        CorpusPreview = new ObservableCollection<string>();

        // 初始化命令
        GenerateSingleCommand = new RelayCommand(async () => await GenerateSingleAsync());
        GenerateBatchCommand = new RelayCommand(async () => await GenerateBatchAsync());
        ClearResultsCommand = new RelayCommand(ClearResults);
        SaveConfigCommand = new RelayCommand(SaveConfig);
        TrainModelCommand = new RelayCommand(async () => await TrainModelAsync());
        StartCrawlCommand = new RelayCommand(async () => await StartCrawlAsync());
        CopyTextCommand = new RelayCommand<string>(async (text) => await CopyTextAsync(text));

        // 加载初始数据
        Dispatcher.UIThread.Post(async () => await LoadInitialDataAsync());
    }

    // 属性
    public double CrazyLevelPercent
    {
        get => _config.CrazyLevel * 100;
        set
        {
            _config.CrazyLevel = value / 100.0;
            OnPropertyChanged();
        }
    }

    public int MinLength
    {
        get => _config.MinLength;
        set
        {
            _config.MinLength = value;
            OnPropertyChanged();
        }
    }

    public int MaxLength
    {
        get => _config.MaxLength;
        set
        {
            _config.MaxLength = value;
            OnPropertyChanged();
        }
    }

    public double RepetitionPercent
    {
        get => _config.RepetitionRate * 100;
        set
        {
            _config.RepetitionRate = value / 100.0;
            OnPropertyChanged();
        }
    }

    public bool UseMarkovChain
    {
        get => _config.UseMarkovChain;
        set
        {
            _config.UseMarkovChain = value;
            OnPropertyChanged();
        }
    }

    public bool UseHybridMode
    {
        get => _config.UseHybridMode;
        set
        {
            _config.UseHybridMode = value;
            OnPropertyChanged();
        }
    }

    public bool EnableSensitiveFilter
    {
        get => _config.EnableSensitiveFilter;
        set
        {
            _config.EnableSensitiveFilter = value;
            OnPropertyChanged();
        }
    }

    public int BatchSize
    {
        get => _config.BatchSize;
        set
        {
            _config.BatchSize = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(BatchButtonText));
        }
    }

    public string BatchButtonText => $"📦 批量生成 ({BatchSize} 条)";

    // 状态属性
    private int _corpusCount;
    public int CorpusCount
    {
        get => _corpusCount;
        set { _corpusCount = value; OnPropertyChanged(); }
    }

    private int _chainSize;
    public int ChainSize
    {
        get => _chainSize;
        set { _chainSize = value; OnPropertyChanged(); }
    }

    private int _sensitiveWordCount;
    public int SensitiveWordCount
    {
        get => _sensitiveWordCount;
        set { _sensitiveWordCount = value; OnPropertyChanged(); }
    }

    private bool _isGenerating;
    public bool IsGenerating
    {
        get => _isGenerating;
        set { _isGenerating = value; OnPropertyChanged(); }
    }

    private bool _isTraining;
    public bool IsTraining
    {
        get => _isTraining;
        set { _isTraining = value; OnPropertyChanged(); }
    }

    private bool _isCrawling;
    public bool IsCrawling
    {
        get => _isCrawling;
        set { _isCrawling = value; OnPropertyChanged(); }
    }

    private string _crawlUrl = "";
    public string CrawlUrl
    {
        get => _crawlUrl;
        set { _crawlUrl = value; OnPropertyChanged(); }
    }

    private string _trainMessage = "";
    public string TrainMessage
    {
        get => _trainMessage;
        set
        {
            _trainMessage = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasTrainMessage));
        }
    }

    public bool HasTrainMessage => !string.IsNullOrEmpty(TrainMessage);

    private bool _trainSuccess;
    public bool TrainSuccess
    {
        get => _trainSuccess;
        set
        {
            _trainSuccess = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TrainMessageBackground));
            OnPropertyChanged(nameof(TrainMessageBorder));
            OnPropertyChanged(nameof(TrainMessageColor));
        }
    }

    public IBrush TrainMessageBackground => TrainSuccess
        ? new SolidColorBrush(Color.FromArgb(38, 16, 185, 129))
        : new SolidColorBrush(Color.FromArgb(38, 239, 68, 68));
    public IBrush TrainMessageBorder => TrainSuccess
        ? new SolidColorBrush(Color.FromRgb(16, 185, 129))
        : new SolidColorBrush(Color.FromRgb(239, 68, 68));
    public IBrush TrainMessageColor => TrainSuccess
        ? new SolidColorBrush(Color.FromRgb(16, 185, 129))
        : new SolidColorBrush(Color.FromRgb(239, 68, 68));

    private string _crawlMessage = "";
    public string CrawlMessage
    {
        get => _crawlMessage;
        set
        {
            _crawlMessage = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasCrawlMessage));
        }
    }

    public bool HasCrawlMessage => !string.IsNullOrEmpty(CrawlMessage);

    private bool _crawlSuccess;
    public bool CrawlSuccess
    {
        get => _crawlSuccess;
        set
        {
            _crawlSuccess = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CrawlMessageBackground));
            OnPropertyChanged(nameof(CrawlMessageBorder));
            OnPropertyChanged(nameof(CrawlMessageColor));
        }
    }

    public IBrush CrawlMessageBackground => CrawlSuccess
        ? new SolidColorBrush(Color.FromArgb(38, 16, 185, 129))
        : new SolidColorBrush(Color.FromArgb(38, 239, 68, 68));
    public IBrush CrawlMessageBorder => CrawlSuccess
        ? new SolidColorBrush(Color.FromRgb(16, 185, 129))
        : new SolidColorBrush(Color.FromRgb(239, 68, 68));
    public IBrush CrawlMessageColor => CrawlSuccess
        ? new SolidColorBrush(Color.FromRgb(16, 185, 129))
        : new SolidColorBrush(Color.FromRgb(239, 68, 68));

    // 集合
    public ObservableCollection<string> GeneratedTexts { get; }
    public ObservableCollection<string> CorpusPreview { get; }

    // 命令
    public ICommand GenerateSingleCommand { get; }
    public ICommand GenerateBatchCommand { get; }
    public ICommand ClearResultsCommand { get; }
    public ICommand SaveConfigCommand { get; }
    public ICommand TrainModelCommand { get; }
    public ICommand StartCrawlCommand { get; }
    public ICommand CopyTextCommand { get; }

    // 方法
    private async Task LoadInitialDataAsync()
    {
        await RefreshStatsAsync();
        await LoadCorpusPreviewAsync();
    }

    private async Task RefreshStatsAsync()
    {
        var corpus = await _crawlerService.LoadCrawledDataAsync();
        CorpusCount = corpus.Count;
        ChainSize = _markovService.GetChainSize();
        var stats = _sensitiveWordService.GetCategoryStats();
        SensitiveWordCount = 0;
        foreach (var count in stats.Values)
        {
            SensitiveWordCount += count;
        }
    }

    private async Task LoadCorpusPreviewAsync()
    {
        var corpus = await _crawlerService.LoadCrawledDataAsync();
        CorpusPreview.Clear();
        // 加载所有语料到预览列表，支持滚动浏览
        foreach (var text in corpus)
        {
            CorpusPreview.Add(text);
        }
    }

    private async Task GenerateSingleAsync()
    {
        IsGenerating = true;
        try
        {
            var text = await Task.Run(() =>
            {
                if (_config.UseHybridMode)
                    return _generator.GenerateHybrid(_config);
                return _generator.Generate(_config);
            });
            await Dispatcher.UIThread.InvokeAsync(() => GeneratedTexts.Insert(0, text));
        }
        finally
        {
            IsGenerating = false;
        }
    }

    private async Task GenerateBatchAsync()
    {
        IsGenerating = true;
        try
        {
            var texts = await Task.Run(() =>
            {
                var results = new System.Collections.Generic.List<string>();
                for (int i = 0; i < _config.BatchSize; i++)
                {
                    var text = _config.UseHybridMode
                        ? _generator.GenerateHybrid(_config)
                        : _generator.Generate(_config);
                    results.Add(text);
                }
                return results;
            });

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                foreach (var text in texts)
                {
                    GeneratedTexts.Insert(0, text);
                }
            });
        }
        finally
        {
            IsGenerating = false;
        }
    }

    private void ClearResults()
    {
        GeneratedTexts.Clear();
    }

    private void SaveConfig()
    {
        _config.SaveToFile();
    }

    private async Task TrainModelAsync()
    {
        IsTraining = true;
        TrainMessage = "正在加载语料库...";
        try
        {
            // 1. 加载现有语料
            var corpus = await _crawlerService.LoadCrawledDataAsync();

            // 2. 尝试合并扩展语料库
            try
            {
                await _crawlerService.MergeExtendedCorpusAsync();
                corpus = await _crawlerService.LoadCrawledDataAsync(); // 重新加载合并后的数据
            }
            catch (Exception ex)
            {
                Console.WriteLine($"合并扩展语料库时出错: {ex.Message}");
            }

            if (corpus.Count == 0)
            {
                TrainMessage = "没有找到语料数据，请先爬取文案或检查Data目录。";
                TrainSuccess = false;
                return;
            }

            TrainMessage = $"正在训练模型，处理 {corpus.Count} 条语料...";

            await Task.Run(() =>
            {
                // 训练马尔可夫链
                _markovService.Train(corpus);
                _markovService.SaveModel();

                // 分析语料并更新词库
                var extracted = _corpusAnalyzer.AnalyzeCorpus(corpus);
                _corpusAnalyzer.MergeLexicon(extracted);
            });

            // 刷新统计信息
            await RefreshStatsAsync();

            TrainMessage = $"✅ 训练完成！已处理 {corpus.Count} 条语料，词链大小: {_markovService.GetChainSize()}";
            TrainSuccess = true;
        }
        catch (Exception ex)
        {
            TrainMessage = $"❌ 训练失败: {ex.Message}";
            TrainSuccess = false;
        }
        finally
        {
            IsTraining = false;
        }
    }

    private async Task StartCrawlAsync()
    {
        // 如果URL为空，使用默认的爬取源
        var urlToUse = string.IsNullOrWhiteSpace(CrawlUrl) ? "tieba.baidu.com" : CrawlUrl;

        IsCrawling = true;
        CrawlMessage = "正在爬取数据...";
        try
        {
            var texts = await _crawlerService.CrawlRaveTextsAsync(urlToUse);
            if (texts.Count == 0)
            {
                CrawlMessage = "❌ 未能从该URL爬取到任何文案。";
                CrawlSuccess = false;
                return;
            }

            await _crawlerService.SaveCrawledDataAsync(texts);

            // 刷新统计
            await RefreshStatsAsync();
            await LoadCorpusPreviewAsync();

            CrawlMessage = $"✅ 成功获取 {texts.Count} 条文案！语料库总计: {CorpusCount} 条";
            CrawlSuccess = true;
        }
        catch (Exception ex)
        {
            CrawlMessage = $"❌ 爬取失败: {ex.Message}";
            CrawlSuccess = false;
        }
        finally
        {
            IsCrawling = false;
        }
    }

    private async Task CopyTextAsync(string? text)
    {
        if (string.IsNullOrEmpty(text)) return;

        if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            var clipboard = desktop.MainWindow?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(text);
            }
        }
    }
}
