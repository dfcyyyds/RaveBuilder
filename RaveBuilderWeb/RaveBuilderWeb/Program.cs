using RaveBuilderWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// 添加控制器支持
builder.Services.AddControllers();

// 注册服务（单例模式）
builder.Services.AddSingleton<TemplateService>();
builder.Services.AddSingleton<LexiconService>();
builder.Services.AddSingleton<PostProcessor>();
builder.Services.AddSingleton<MarkovChainService>();
builder.Services.AddSingleton<RaveGeneratorService>();

// 添加 CORS 支持
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 初始化生成服务（预加载数据）
var generator = app.Services.GetRequiredService<RaveGeneratorService>();

// 启用 CORS
app.UseCors();

// 启用静态文件
app.UseStaticFiles();

// 启用路由
app.UseRouting();

// 映射控制器
app.MapControllers();

// 根路径返回 index.html
app.MapFallbackToFile("index.html");

app.Run();
