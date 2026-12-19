using Ateliers.Ai.Mcp.Services;

namespace Ateliers.Ai.Mcp.Stdio.Copilot;

public class AppSettings :
    IVoicevoxServiceOptions,
    IVoicePeakServiceOptions,
    IMarpServiceOptions,
    IFfmpegServiceOptions,
    IPresentationVideoOptions
{
    #region --- General Settings ---

    /// <summary>
    /// 出力ディレクトリのルートパス
    /// </summary>
    public string? OutputRootDirectory { get; init; } = "output";

    #endregion

    #region --- IVoicevoxServiceOptions ---

    public required string ResourcePath { get; init; } = @"C:\Program Files\VOICEVOX\vv-engine";

    public uint DefaultStyleId { get; init; } = 0;

    public IReadOnlyCollection<string>? VoiceModelNames { get; init; } = new[] { "0.vvm" };

    public string VoicevoxOutputDirectoryName { get; init; } = "voicevox";

    /// <summary>
    /// VOICEVOX 用のコンテンツ生成ナレッジオプション群
    /// </summary>
    public IList<VoicevoxGenerationKnowledgeOptions> VoicevoxKnowledgeOptions { get; init; } = new List<VoicevoxGenerationKnowledgeOptions>();

    #endregion

    #region --- IVoicePeakServiceOptions ---

    /// <summary>
    /// VOICEPEAK 実行ファイルのパス
    /// </summary>
    public required string VoicePeakExecutablePath { get; init; } = @"C:\Program Files\VOICEPEAK\VoicePeak.exe";

    /// <summary>
    /// デフォルトのナレーター名
    /// </summary>
    public string? DefaultNarrator { get; init; } = "Frimomen";

    /// <summary>
    /// VOICEPEAK 出力用のディレクトリ名（デフォルト: voicepeak）
    /// </summary>
    public string VoicePeakOutputDirectoryName { get; init; } = "voicepeak";

    /// <summary>
    /// VOICEPEAK 用のコンテンツ生成ナレッジオプション群
    /// </summary>
    public IList<VoicePeakGenerationKnowledgeOptions> VoicePeakKnowledgeOptions { get; init; } = new List<VoicePeakGenerationKnowledgeOptions>();

    #endregion

    #region --- IMarpServiceOptions ---

    /// <summary>
    /// Marp実行可能ファイルのパス
    /// </summary>
    public string MarpExecutablePath { get; init; } = "marp";

    /// <summary>
    /// Marp出力ディレクトリ名
    /// </summary>
    public string MarpOutputDirectoryName { get; init; } = "marp";

    /// <summary>
    /// スライド区切り見出しのリスト
    /// default: "#", "##"
    /// </summary>
    public IReadOnlyList<string> SeparatorHeadingPrefixList { get; init; } = new List<string> { "#", "##" };

    /// <summary>
    /// MARP 用のコンテンツ生成ナレッジオプション群
    /// </summary>
    public IList<MarpGenerationKnowledgeOptions> MarpKnowledgeOptions { get; init; } = new List<MarpGenerationKnowledgeOptions>();

    #endregion

    #region --- IFfmpegServiceOptions ---

    public string FfmpegExecutablePath { get; init; } = "ffmpeg";

    public string MediaOutputDirectoryName { get; init; } = "media";

    public IList<FfmpegGenerationKnowledgeOptions> FfmpegKnowledgeOptions { get; init; } = new List<FfmpegGenerationKnowledgeOptions>();

    #endregion

    #region --- IPresentationVideoOptions ---

    public IList<PresentationVideoGenerationKnowledgeOptions> PresentationVideoKnowledgeOptions { get; init; } = new List<PresentationVideoGenerationKnowledgeOptions>();

    #endregion
}
