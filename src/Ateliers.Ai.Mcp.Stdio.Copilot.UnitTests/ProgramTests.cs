using Ateliers.Ai.Mcp;
using Ateliers.Ai.Mcp.DependencyInjection;
using Ateliers.Ai.Mcp.Logging;
using Ateliers.Ai.Mcp.Logging.DependencyInjection;
using Ateliers.Ai.Mcp.Stdio.Copilot;
using Ateliers.Ai.Mcp.Services;
using Ateliers.Ai.Mcp.Services.Ffmpeg;
using Ateliers.Ai.Mcp.Services.Marp;
using Ateliers.Ai.Mcp.Services.PresentationVideo;
using Ateliers.Ai.Mcp.Services.Voicevox;
using Ateliers.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class DependencyInjectionTests
{
    [Fact]
    public void CanResolve_VoicevoxService_From_DI()
    {
        // ---------- Arrange ----------
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        // MCP 実行コンテキストを登録
        services.AddMcpExecutionContext();

        // MCP ロギングを登録
        services.AddMcpLogging(logging =>
        {
            logging
                .SetMinimumLevel(LogLevel.Debug)    // 最小ログレベル
                .AddFile();                        // ファイル出力（デフォルト: ./logs/app/mcp-*.log）
        });


        // AppSettings 読み込み
        var appSettings = configuration
            .GetSection("AppSettings")
            .Get<AppSettings>()
            ?? throw new InvalidOperationException("AppSettings is not configured.");

        // DI 構築（Program.cs と同じ）
        services.AddSingleton(appSettings);

        services.AddSingleton<IVoicevoxServiceOptions>(sp =>
            sp.GetRequiredService<AppSettings>());

        services.AddSingleton<IMarpServiceOptions>(sp =>
            sp.GetRequiredService<AppSettings>());

        services.AddSingleton<IFfmpegServiceOptions>(sp =>
            sp.GetRequiredService<AppSettings>());

        services.AddSingleton<IPresentationVideoOptions>(sp =>
            sp.GetRequiredService<AppSettings>());

        services.AddSingleton<IGenerateVoiceService, VoicevoxService>();
        services.AddSingleton<IGenerateSlideService, MarpService>();
        services.AddSingleton<IMediaComposerService, FfmpegService>();
        services.AddSingleton<IPresentationVideoGenerator, PresentationVideoService>();

        var provider = services.BuildServiceProvider();

        // ---------- Act ----------
        var generateVoiceService = provider.GetService<IGenerateVoiceService>();
        var presentationService = provider.GetService<IPresentationVideoGenerator>();

        // ---------- Assert ----------
        Assert.NotNull(generateVoiceService);
        Assert.NotNull(presentationService);
        var generateVoiceServiceResult1 = generateVoiceService!.GetContentGenerationGuide();
        var generateVoiceServiceResult2 = generateVoiceService!.GetServiceKnowledgeContents();
        var presentationServiceResult1 = presentationService!.GetContentGenerationGuide();
        var presentationServiceResult2 = presentationService!.GetServiceKnowledgeContents();
    }
}
