using Ateliers.Ai.Mcp.Stdio.Claude;
using Ateliers.Ai.Mcp.Services;
using Ateliers.Ai.Mcp.Services.Ffmpeg;
using Ateliers.Ai.Mcp.Services.GenericModels;
using Ateliers.Ai.Mcp.Services.Marp;
using Ateliers.Ai.Mcp.Services.Notion;
using Ateliers.Ai.Mcp.Services.PresentationVideo;
using Ateliers.Ai.Mcp.Services.Voicevox;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text;

// UTF-8エンコーディングを明示的に設定
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(args);

// ログを完全に無効化（stdioの干渉を防ぐ）
builder.Logging.ClearProviders();
builder.Logging.SetMinimumLevel(LogLevel.None);

// 実行ファイルのディレクトリを取得
var assemblyLocation = Assembly.GetExecutingAssembly().Location;
var assemblyDirectory = Path.GetDirectoryName(assemblyLocation)!;

// 設定ファイルを実行ファイルと同じディレクトリから読み込む
builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(assemblyDirectory)
    .AddJsonFile("AppSettings.json", optional: false);

// オプションを早期に取得
var options = builder.Configuration
    .GetSection("PresentationVideo")
    .Get<PresentationVideoServiceOptions>();

if (options?.ResourcePath != null && Directory.Exists(options.ResourcePath))
{
    NativeLibraryPath.Use(options.ResourcePath);
}
// 設定オブジェクトを作成
builder.Services.AddSingleton(sp => options
    ?? throw new InvalidOperationException("PresentationVideo settings not found"));

// 同じインスタンスを各インターフェース型で登録
builder.Services.AddSingleton<IPresentationVideoOptions>(sp =>
    sp.GetRequiredService<PresentationVideoServiceOptions>());

builder.Services.AddSingleton<IVoicevoxServiceOptions>(sp =>
    sp.GetRequiredService<PresentationVideoServiceOptions>());

builder.Services.AddSingleton<IMarpServiceOptions>(sp =>
    sp.GetRequiredService<PresentationVideoServiceOptions>());

builder.Services.AddSingleton<IFfmpegServiceOptions>(sp =>
    sp.GetRequiredService<PresentationVideoServiceOptions>());

// サービス登録
builder.Services.AddSingleton<IGenerateVoiceService, VoicevoxService>();
builder.Services.AddSingleton<IGenerateSlideService, MarpService>();
builder.Services.AddSingleton<IMediaComposerService, FfmpegService>();
builder.Services.AddSingleton<IPresentationVideoGenerator, PresentationVideoService>();

// メモリキャッシュを追加
builder.Services.AddMemoryCache();

// NotionSettingsをシングルトンとして登録
builder.Services.AddSingleton<NotionSettings>();

// Serviceをシングルトンとして登録
builder.Services.AddSingleton<NotionTasksService>();
builder.Services.AddSingleton<NotionIdeasService>();
builder.Services.AddSingleton<NotionReadingListService>();

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var app = builder.Build();
await app.RunAsync();
