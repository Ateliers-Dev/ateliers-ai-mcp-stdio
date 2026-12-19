using Ateliers.Ai.Mcp.Stdio.Claude;
using Ateliers.Ai.Mcp.Services.GenericModels;
using Ateliers.Ai.Mcp.Services.Notion;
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

// メモリキャッシュを追加
builder.Services.AddMemoryCache();

// NotionSettingsをシングルトンとして登録
builder.Services.AddSingleton<NotionSettings>();

// Serviceをシングルトンとして登録
builder.Services.AddSingleton<NotionTasksService>();
builder.Services.AddSingleton<NotionIdeasService>();
builder.Services.AddSingleton<NotionReadingListService>();

// MCPサーバー設定
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var app = builder.Build();
await app.RunAsync();
