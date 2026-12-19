using Ateliers.Ai.Mcp;
using Ateliers.Ai.Mcp.Logging;
using Ateliers.Ai.Mcp.Logging.DependencyInjection;
using Ateliers.Ai.Mcp.Stdio.Copilot;
using Ateliers.Ai.Mcp.Services;
using Ateliers.Ai.Mcp.Services.Ffmpeg;
using Ateliers.Ai.Mcp.Services.GenericModels;
using Ateliers.Ai.Mcp.Services.Marp;
using Ateliers.Ai.Mcp.Services.Notion;
using Ateliers.Ai.Mcp.Services.PresentationVideo;
using Ateliers.Ai.Mcp.Services.Voicevox;
using Ateliers.Ai.Mcp.Tools.McpLogAnalyzer;
using Ateliers.Ai.Mcp.Tools.Presentation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text;

// UTF-8エンコーディングを明示的に設定
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// DIの前に早期ロガーを作成（Program.cs内でログを使用するため）
var logger = new FileMcpLogger(new McpLoggerOptions(Ateliers.Logging.LogLevel.Debug, "app", false));

logger.Info("=== Program starting ===");

var builder = Host.CreateApplicationBuilder(args);

// Loggerの登録（ファイルのみ、Consoleは無効化してstdioの干渉を防ぐ）
builder.Services.AddMcpLogging(logging =>
{
    logging
        .SetMinimumLevel(Ateliers.Logging.LogLevel.Debug) // デバッグレベルに変更
        .AddFile(); // コンソールは削除、ファイルのみ
});

// IMcpLogReader を IMcpLogger と同じインスタンスとして登録
builder.Services.AddSingleton<IMcpLogReader>(sp =>
    sp.GetRequiredService<IMcpLogger>() as IMcpLogReader
    ?? throw new InvalidOperationException("IMcpLogger does not implement IMcpLogReader"));

// Microsoft.Extensions.Loggingのコンソール出力のみ無効化
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);

// 実行ファイルのディレクトリを取得
var assemblyLocation = Assembly.GetExecutingAssembly().Location;
var assemblyDirectory = Path.GetDirectoryName(assemblyLocation)!;

logger.Debug($"Assembly location: {assemblyLocation}");
logger.Debug($"Assembly directory: {assemblyDirectory}");

// 単一ファイル発行対応：実行ファイルの実際のパスを取得
string baseDirectory;
if (string.IsNullOrEmpty(Environment.ProcessPath))
{
    baseDirectory = AppContext.BaseDirectory;
    logger.Debug($"Using AppContext.BaseDirectory: {baseDirectory}");
}
else
{
    // 実行ファイルのディレクトリを取得
    baseDirectory = Path.GetDirectoryName(Environment.ProcessPath)!;
    logger.Debug($"Using Environment.ProcessPath directory: {baseDirectory}");
}

// AppSettings.json が存在しない場合、作成する
var appSettingsPath = Path.Combine(baseDirectory, "AppSettings.json");
logger.Debug($"AppSettings path: {appSettingsPath}");

if (!File.Exists(appSettingsPath))
{
    logger.Info("AppSettings.json not found, creating default settings");
    var defaultSettings = new PresentationVideoServiceOptions
    {
        ResourcePath = @"C:\Program Files\VOICEVOX\vv-engine",
        OutputRootDirectory = Path.Combine(baseDirectory, "output"),
        VoiceModelNames = new[] { "0.vvm" },
        DefaultStyleId = 0,
        MarpExecutablePath = "marp",
        FfmpegExecutablePath = "ffmpeg"
    };
    var defaultJson = System.Text.Json.JsonSerializer.Serialize(
        defaultSettings,
        new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });
    File.WriteAllText(appSettingsPath, defaultJson, Encoding.UTF8);
    logger.Info("Default AppSettings.json created");
}
else
{
    logger.Info("AppSettings.json found");
}

// 設定ファイルを実行ファイルと同じディレクトリから読み込む
builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(baseDirectory)
    .AddJsonFile("AppSettings.json", optional: false, reloadOnChange: true);

logger.Info("Configuration loaded from AppSettings.json");

// 設定ファイルの登録
var appSettings = builder.Configuration
    .GetSection("AppSettings")
    .Get<AppSettings>()
    ?? throw new InvalidOperationException("AppSettings is not configured.");
builder.Services.AddSingleton(appSettings);

// 同じインスタンスを各インターフェース型で登録
builder.Services.AddSingleton<IPresentationVideoOptions>(sp =>
    sp.GetRequiredService<AppSettings>());

builder.Services.AddSingleton<IVoicevoxServiceOptions>(sp =>
    sp.GetRequiredService<AppSettings>());

builder.Services.AddSingleton<IMarpServiceOptions>(sp =>
    sp.GetRequiredService<AppSettings>());

builder.Services.AddSingleton<IFfmpegServiceOptions>(sp =>
    sp.GetRequiredService<AppSettings>());

// サービス登録
builder.Services.AddSingleton<IGenerateVoiceService, VoicevoxService>();
builder.Services.AddSingleton<IGenerateSlideService, MarpService>();
builder.Services.AddSingleton<IMediaComposerService, FfmpegService>();
builder.Services.AddSingleton<IPresentationVideoGenerator, PresentationVideoService>();

// MCPサーバー設定
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly(typeof(PresentationVideoTool).Assembly)
    .WithToolsFromAssembly(typeof(McpLogAnalyzerTool).Assembly);

// ビルドと実行
logger.Info("Building application host");
var app = builder.Build();

// ちょっとテスト
var service = app.Services.GetService<IPresentationVideoGenerator>();
if (service == null)
{
    logger.Error("Failed to resolve IPresentationVideoGenerator from DI");
}
else
{
    logger.Info("Successfully resolved IPresentationVideoGenerator from DI");
    var text1 = service.GetServiceKnowledgeContents();
    var text2 = service.GetContentGenerationGuide();
    logger.Debug("Service Knowledge Contents:");
    logger.Debug(text1.Aggregate((a, b) => a + "\n---\n" + b));
    logger.Debug("Content Generation Guide:");
    logger.Debug(text2);
}

var mcpLogReader = app.Services.GetService<IMcpLogReader>();
if (mcpLogReader == null)
{
    logger.Error("Failed to resolve IMcpLogReader from DI");
}
else
{
    logger.Info("Successfully resolved IMcpLogReader from DI");
}

logger.Info("Starting MCP server");
await app.RunAsync();

logger.Info("=== Program ended ===");
