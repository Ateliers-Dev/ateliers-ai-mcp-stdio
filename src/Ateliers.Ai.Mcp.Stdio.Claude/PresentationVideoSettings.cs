using System;
using System.Collections.Generic;
using System.Text;

namespace Ateliers.Ai.Mcp.Stdio.Claude;

public class PresentationVideoSettings
{
    public string OutputRootDirectory { get; set; } = "";

    // Voice
    public string ResourcePath { get; set; } = "";
    public string[] VoiceModelNames { get; set; } = [];
    public string VoicevoxOutputDirectoryName { get; set; } = "voicevox";

    // Slide
    public string MarpExecutablePath { get; set; } = "";
    public string MarpOutputDirectoryName { get; set; } = "marp";

    // Media
    public string FfmpegExecutablePath { get; set; } = "";
    public string MediaOutputDirectoryName { get; set; } = "media";
}
