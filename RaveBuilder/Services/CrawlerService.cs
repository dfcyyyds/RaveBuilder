using HtmlAgilityPack;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;

namespace RaveBuilder.Services;

public class CrawlerService
{
    private readonly HttpClient _httpClient;
    private readonly string[] _abstractKeywords = { "抽象", "发疯", "哈哈", "笑死", "绝了", "离谱", "救命", "麻了", "裂开" };

    public CrawlerService()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept",
            "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "zh-CN,zh;q=0.9,en;q=0.8");
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    /// <summary>
    /// 统一入口：根据 URL 选择不同站点的抓取方式，并做抽象文案过滤。
    /// 支持多种网站的专门爬取和通用网页爬取。
    /// </summary>
    public async Task<List<string>> CrawlRaveTextsAsync(string url)
    {
        var texts = new List<string>();

        try
        {
            Console.WriteLine($"正在爬取网页: {url}");

            if (url.Contains("tieba.baidu.com", StringComparison.OrdinalIgnoreCase) ||
                url.Contains("tieba", StringComparison.OrdinalIgnoreCase))
            {
                texts.AddRange(await CrawlTiebaAsync(url));
            }
            else if (url.Contains("xiaohongshu.com", StringComparison.OrdinalIgnoreCase) ||
                     url.Contains("xiaohongshu", StringComparison.OrdinalIgnoreCase) ||
                     url.Contains("xhs.com", StringComparison.OrdinalIgnoreCase))
            {
                texts.AddRange(await CrawlXiaohongshuAsync(url));
            }
            else if (url.Contains("weibo.com", StringComparison.OrdinalIgnoreCase))
            {
                texts.AddRange(await CrawlWeiboAsync(url));
            }
            else if (url.Contains("douyin.com", StringComparison.OrdinalIgnoreCase))
            {
                texts.AddRange(await CrawlDouyinAsync(url));
            }
            else if (url.Contains("bilibili.com", StringComparison.OrdinalIgnoreCase))
            {
                texts.AddRange(await CrawlBilibiliAsync(url));
            }
            else
            {
                // 其他站点使用增强的通用抓取逻辑
                texts.AddRange(await CrawlGenericWebsiteAsync(url));
            }

            Console.WriteLine($"从网页提取到 {texts.Count} 条原始文本");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"爬取错误: {ex.Message}");
        }

        // 过滤出符合抽象文案特征的内容
        var filteredTexts = FilterAbstractTexts(texts);
        Console.WriteLine($"过滤后得到 {filteredTexts.Count} 条抽象发疯文案");

        return filteredTexts;
    }

    /// <summary>
    /// 增强的通用网站爬取方法
    /// </summary>
    private async Task<List<string>> CrawlGenericWebsiteAsync(string url)
    {
        var texts = new List<string>();

        try
        {
            var response = await _httpClient.GetStringAsync(url);
            var doc = new HtmlDocument();
            doc.LoadHtml(response);

            // 多层级文本提取策略
            var contentSelectors = new[]
            {
                // 评论和讨论内容
                "//div[contains(@class, 'comment')]//text()[string-length(.) > 5]",
                "//div[contains(@class, 'reply')]//text()[string-length(.) > 5]",
                "//div[contains(@class, 'discussion')]//text()[string-length(.) > 5]",
                
                // 帖子和文章内容
                "//div[contains(@class, 'content')]//text()[string-length(.) > 8]",
                "//div[contains(@class, 'post')]//text()[string-length(.) > 8]",
                "//div[contains(@class, 'article')]//text()[string-length(.) > 8]",
                
                // 聊天和消息
                "//div[contains(@class, 'message')]//text()[string-length(.) > 5]",
                "//div[contains(@class, 'chat')]//text()[string-length(.) > 5]",
                
                // 段落文本
                "//p//text()[string-length(.) > 8]",
                
                // span 和 div 文本（但要足够长）
                "//span//text()[string-length(.) > 10]",
                "//div//text()[string-length(.) > 15]"
            };

            foreach (var selector in contentSelectors)
            {
                try
                {
                    var nodes = doc.DocumentNode.SelectNodes(selector);
                    if (nodes != null)
                    {
                        foreach (var node in nodes)
                        {
                            var text = HttpUtility.HtmlDecode(node.InnerText).Trim();
                            if (IsValidText(text))
                            {
                                texts.Add(text);
                            }
                        }
                    }
                }
                catch
                {
                    // 继续尝试其他选择器
                    continue;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"通用网站爬取错误: {ex.Message}");
        }

        return texts;
    }

    /// <summary>
    /// 微博专门爬取
    /// </summary>
    private async Task<List<string>> CrawlWeiboAsync(string url)
    {
        var texts = new List<string>();

        try
        {
            var response = await _httpClient.GetStringAsync(url);
            var doc = new HtmlDocument();
            doc.LoadHtml(response);

            // 微博内容选择器
            var weiboSelectors = new[]
            {
                "//div[contains(@class, 'WB_text')]//text()",
                "//div[contains(@class, 'WB_detail')]//text()",
                "//div[contains(@class, 'txt')]//text()",
                "//span[contains(@class, 'ctt')]//text()",
                "//div[contains(@node-type, 'feed_list_content')]//text()"
            };

            foreach (var selector in weiboSelectors)
            {
                var nodes = doc.DocumentNode.SelectNodes(selector);
                if (nodes != null)
                {
                    foreach (var node in nodes)
                    {
                        var text = HttpUtility.HtmlDecode(node.InnerText).Trim();
                        if (IsValidText(text))
                        {
                            texts.Add(text);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"微博爬取错误: {ex.Message}");
        }

        return texts;
    }

    /// <summary>
    /// 抖音专门爬取
    /// </summary>
    private async Task<List<string>> CrawlDouyinAsync(string url)
    {
        // 抖音主要是视频内容，文本较少，使用通用方法
        return await CrawlGenericWebsiteAsync(url);
    }

    /// <summary>
    /// B站专门爬取
    /// </summary>
    private async Task<List<string>> CrawlBilibiliAsync(string url)
    {
        var texts = new List<string>();

        try
        {
            var response = await _httpClient.GetStringAsync(url);
            var doc = new HtmlDocument();
            doc.LoadHtml(response);

            // B站评论和弹幕选择器
            var biliSelectors = new[]
            {
                "//div[contains(@class, 'reply-item')]//text()",
                "//div[contains(@class, 'reply-content')]//text()",
                "//span[contains(@class, 'reply-text')]//text()",
                "//div[contains(@class, 'danmu')]//text()",
                "//div[contains(@class, 'comment')]//text()"
            };

            foreach (var selector in biliSelectors)
            {
                var nodes = doc.DocumentNode.SelectNodes(selector);
                if (nodes != null)
                {
                    foreach (var node in nodes)
                    {
                        var text = HttpUtility.HtmlDecode(node.InnerText).Trim();
                        if (IsValidText(text))
                        {
                            texts.Add(text);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"B站爬取错误: {ex.Message}");
        }

        return texts;
    }

    /// <summary>
    /// 检查文本是否有效（长度合适，不是垃圾内容）
    /// </summary>
    private bool IsValidText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        if (text.Length < 8 || text.Length > 500) return false;

        // 排除纯数字、纯英文、纯符号
        if (Regex.IsMatch(text, @"^\d+$")) return false;
        if (Regex.IsMatch(text, @"^[a-zA-Z\s]+$")) return false;
        if (Regex.IsMatch(text, @"^[^\u4e00-\u9fa5]+$")) return false;

        // 必须包含中文
        if (!Regex.IsMatch(text, @"[\u4e00-\u9fa5]")) return false;

        return true;
    }

    /// <summary>
    /// 贴吧抓取：目前复用通用 HTML 文本提取，再做抽象过滤。
    /// </summary>
    private async Task<List<string>> CrawlTiebaAsync(string url)
    {
        try
        {
            // 简单延时，降低被反爬几率
            await Task.Delay(2000);
            var texts = await CrawlGenericAsync(url);
            return texts;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"贴吧爬取错误: {ex.Message}");
            return new List<string>();
        }
    }

    /// <summary>
    /// 小红书抓取：专门处理小红书的反爬机制
    /// </summary>
    private async Task<List<string>> CrawlXiaohongshuAsync(string url)
    {
        var texts = new List<string>();

        try
        {
            Console.WriteLine("正在尝试绕过小红书反爬机制...");

            // 使用HttpClientHandler配置
            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = true,
                MaxAutomaticRedirections = 5,
                UseCookies = true
            };

            using var client = new HttpClient(handler);
            client.Timeout = TimeSpan.FromSeconds(60);

            // 添加更真实的浏览器请求头
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
            client.DefaultRequestHeaders.Add("Accept-Language", "zh-CN,zh;q=0.9,en;q=0.8");
            client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
            client.DefaultRequestHeaders.Add("Referer", "https://www.xiaohongshu.com/");
            client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
            client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
            client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");
            client.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Chromium\";v=\"122\", \"Not(A:Brand\";v=\"24\", \"Google Chrome\";v=\"122\"");
            client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
            client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");

            await Task.Delay(3000);

            try
            {
                var response = await client.GetStringAsync(url);
                var doc = new HtmlDocument();
                doc.LoadHtml(response);

                // 小红书页面结构选择器
                var xhsSelectors = new[]
                {
                    "//div[contains(@class, 'note-text')]//text()",
                    "//div[contains(@class, 'content')]//text()",
                    "//span[contains(@class, 'note-content')]//text()",
                    "//div[contains(@class, 'title')]//text()",
                    "//div[contains(@class, 'desc')]//text()",
                    "//p//text()",
                    "//span//text()"
                };

                foreach (var selector in xhsSelectors)
                {
                    var nodes = doc.DocumentNode.SelectNodes(selector);
                    if (nodes != null)
                    {
                        foreach (var node in nodes)
                        {
                            var text = HttpUtility.HtmlDecode(node.InnerText).Trim();
                            if (!string.IsNullOrEmpty(text) && text.Length > 10)
                            {
                                texts.Add(text);
                            }
                        }
                    }
                }

                Console.WriteLine($"小红书爬取到 {texts.Count} 条原始文本");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"小红书HTTP错误: {ex.Message}");
                Console.WriteLine("提示：小红书有较强的反爬机制，建议手动复制文案或使用API");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"小红书爬取错误: {ex.Message}");
        }

        return texts;
    }

    /// <summary>
    /// 通用 HTML 文本抓取：提取 p/div/span 中的可见文本。
    /// </summary>
    private async Task<List<string>> CrawlGenericAsync(string url)
    {
        var texts = new List<string>();
        try
        {
            var response = await _httpClient.GetStringAsync(url);
            var doc = new HtmlDocument();
            doc.LoadHtml(response);

            // 通用文本提取：p标签、div标签、span标签
            var textNodes = doc.DocumentNode.SelectNodes("//p//text() | //div//text() | //span//text()");
            if (textNodes != null)
            {
                foreach (var node in textNodes)
                {
                    var text = HttpUtility.HtmlDecode(node.InnerText).Trim();
                    if (!string.IsNullOrEmpty(text) && text.Length > 8)
                    {
                        texts.Add(text);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"通用爬取错误: {ex.Message}");
        }

        return texts;
    }

    /// <summary>
    /// 过滤出包含抽象文案关键词或语言模式的文本。
    /// 增强版过滤器，能更准确识别抽象发疯文案特征。
    /// </summary>
    private List<string> FilterAbstractTexts(List<string> texts)
    {
        var filtered = new List<string>();

        foreach (var text in texts)
        {
            var cleanText = CleanText(text);
            if (string.IsNullOrEmpty(cleanText) || cleanText.Length < 10 || cleanText.Length > 500)
            {
                continue;
            }

            // 计算抽象文案评分
            int score = CalculateAbstractScore(cleanText);

            // 评分超过阈值的文本被认为是抽象文案
            if (score >= 3)
            {
                filtered.Add(cleanText);
            }
        }

        return filtered.Distinct().ToList();
    }

    /// <summary>
    /// 计算文本的抽象文案评分
    /// </summary>
    private int CalculateAbstractScore(string text)
    {
        int score = 0;

        // 1. 基础关键词检查 (+2分)
        var keywords = new[] { "抽象", "发疯", "笑死", "绝了", "离谱", "救命", "麻了", "裂开", "破防", "整活" };
        if (keywords.Any(k => text.Contains(k)))
            score += 2;

        // 2. 网络用语检查 (+2分)
        var netSlangs = new[] { "yyds", "emo", "摆烂", "内卷", "躺平", "梗", "蚌埠住了", "集美", "姐妹们" };
        if (netSlangs.Any(s => text.Contains(s)))
            score += 2;

        // 3. 第一人称发疯表达 (+2分)
        var firstPersonPatterns = new[] { "我笑", "我发疯", "我直接", "我整个", "我真的", "我已经", "我现在" };
        if (firstPersonPatterns.Any(p => text.Contains(p)))
            score += 2;

        // 4. 夸张表达 (+1分)
        var exaggerations = new[] { "直接", "整个", "完全", "彻底", "根本", "简直", "太过", "巨" };
        if (exaggerations.Any(e => text.Contains(e)))
            score += 1;

        // 5. 多重感叹号 (+2分)
        if (Regex.IsMatch(text, @"[！!]{2,}"))
            score += 2;

        // 6. 重复笑声 (+3分)
        if (Regex.IsMatch(text, @"(哈){3,}|(嘿){3,}|(嘻){3,}|(呜){3,}"))
            score += 3;

        // 7. 表情符号 (+1分)
        if (Regex.IsMatch(text, @"[😂🤣😭💀😅😆🔥✨]"))
            score += 1;

        // 8. 典型句式模式 (+2分)
        var patterns = new[]
        {
            @"我.*笑.*了",
            @"万万没想到.*",
            @"谁.*想到.*",
            @"结果.*了",
            @"我.*到.*了",
            @"太.*了",
            @"不是.*吧"
        };
        if (patterns.Any(p => Regex.IsMatch(text, p)))
            score += 2;

        // 9. 身体部位夸张描述 (+1分)
        var bodyParts = new[] { "脑花", "头发", "眼睛", "嘴", "腿", "手", "肚子", "心脏" };
        var bodyActions = new[] { "笑", "震", "飞", "掉", "炸", "裂", "散" };
        if (bodyParts.Any(part => text.Contains(part)) && bodyActions.Any(action => text.Contains(action)))
            score += 1;

        // 10. 物理现象描述 (+2分)
        var physicalEffects = new[] { "震", "飞", "裂", "炸", "蹦", "跳", "转", "滚" };
        if (physicalEffects.Any(effect => text.Contains(effect)))
            score += 2;

        return score;
    }

    /// <summary>
    /// 清理文本，移除多余的空白字符和特殊符号。
    /// </summary>
    private string CleanText(string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        // 移除HTML实体
        text = HttpUtility.HtmlDecode(text);

        // 移除多余的空白字符
        text = Regex.Replace(text, @"\s+", " ").Trim();

        // 移除URL
        text = Regex.Replace(text, @"https?://[^\s]+", string.Empty).Trim();

        // 移除@用户名
        text = Regex.Replace(text, @"@[^\s]+", string.Empty).Trim();

        // 移除话题标签
        text = Regex.Replace(text, @"#[^#]+#", string.Empty).Trim();

        return text;
    }

    /// <summary>
    /// 检查文本是否符合抽象文案的语言模式。
    /// </summary>
    private bool IsAbstractPattern(string text)
    {
        // 包含大量感叹号
        if (Regex.IsMatch(text, @"[！!]{2,}"))
            return true;

        // 包含重复的笑声
        if (Regex.IsMatch(text, @"(哈){3,}|(嘿){3,}|(呜){3,}"))
            return true;

        // 包含典型的网络用语
        var netSlangs = new[] { "yyds", "emo", "破防", "内卷", "躺平", "摆烂", "整活", "梗", "蚌埠住了" };
        if (netSlangs.Any(slang => text.Contains(slang)))
            return true;

        // 包含表情符号
        if (Regex.IsMatch(text, @"[😂🤣😭💀😅😆]"))
            return true;

        return false;
    }

    public async Task SaveCrawledDataAsync(List<string> texts)
    {
        // 确保目录存在
        var dataDir = "Data";
        if (!Directory.Exists(dataDir))
        {
            Directory.CreateDirectory(dataDir);
        }

        var path = Path.Combine(dataDir, "crawled_data.json");

        // 加载现有数据并合并
        var existingTexts = await LoadCrawledDataAsync();
        int newCount = 0;
        foreach (var text in texts)
        {
            if (!existingTexts.Contains(text))
            {
                existingTexts.Add(text);
                newCount++;
            }
        }

        var crawledData = new { crawled_texts = existingTexts };
        var json = JsonSerializer.Serialize(crawledData, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        await File.WriteAllTextAsync(path, json);
        Console.WriteLine($"语料保存完成: 新增 {newCount} 条，总计 {existingTexts.Count} 条");
    }

    public async Task<List<string>> LoadCrawledDataAsync()
    {
        // 尝试多个可能的路径
        var possiblePaths = new[]
        {
            "Data/crawled_data.json",
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data/crawled_data.json")
        };

        foreach (var path in possiblePaths)
        {
            if (File.Exists(path))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(path);
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("crawled_texts", out var textsElement))
                    {
                        var loadedTexts = new List<string>();
                        foreach (var item in textsElement.EnumerateArray())
                        {
                            var text = item.GetString();
                            if (!string.IsNullOrEmpty(text))
                            {
                                loadedTexts.Add(text);
                            }
                        }
                        Console.WriteLine($"从 {path} 加载了 {loadedTexts.Count} 条语料");
                        return loadedTexts;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"读取语料错误 ({path}): {ex.Message}");
                }
            }
        }

        return new List<string>();
    }

    public async Task<List<string>> LoadExtendedCorpusAsync()
    {
        var texts = new List<string>();

        // 加载扩展语料库
        var extendedPath = "Data/extended_corpus.json";
        if (File.Exists(extendedPath))
        {
            try
            {
                var json = await File.ReadAllTextAsync(extendedPath);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.TryGetProperty("extended_abstract_texts", out var textsElement))
                {
                    foreach (var item in textsElement.EnumerateArray())
                    {
                        var text = item.GetString();
                        if (!string.IsNullOrEmpty(text))
                        {
                            texts.Add(text);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取扩展语料库错误: {ex.Message}");
            }
        }

        return texts;
    }

    public async Task MergeExtendedCorpusAsync()
    {
        var extendedTexts = await LoadExtendedCorpusAsync();
        if (extendedTexts.Count > 0)
        {
            await SaveCrawledDataAsync(extendedTexts);
            Console.WriteLine($"已合并 {extendedTexts.Count} 条扩展语料到主数据库");
        }
    }
}
