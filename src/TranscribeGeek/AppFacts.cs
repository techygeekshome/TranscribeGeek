using TechyGeeksHome.Common;

namespace TranscribeGeek;

/// <summary>
/// Everything the shared About window and update check need to know about this app. One place,
/// so the wording here and the wording on the product page can be kept in step.
/// </summary>
internal static class AppFacts
{
    public static readonly AppInfo Info = new()
    {
        Name = "TranscribeGeek",
        Tagline = "Turns recordings into text, on your own machine",
        Description =
            "Drop in audio or video and TranscribeGeek writes out a transcript and, if you want one, " +
            "a subtitle file. It uses OpenAI's Whisper speech models running locally through " +
            "whisper.cpp - there is no account, no server, no upload and no per-minute limit. " +
            "It can also work out who is speaking, labelling each line Speaker 1, Speaker 2 and " +
            "so on. The recording never leaves the computer it is on.",
        GitHubOwner = "techygeekshome",
        GitHubRepo = "TranscribeGeek",
        ProductUrl = "https://techygeekshome.info/transcribegeek/",
        IconUri = "avares://TranscribeGeek/Assets/transcribegeek.png",
        LicenceLine = "Free to use, including at work. GPL-3.0. No paid tier, ever.",
        Guides = new[]
        {
            new Guide("Clean up a noisy recording first", "https://techygeekshome.info/soundgeek-free-audio-cleanup-windows/"),
            new Guide("Translate subtitles and documents", "https://techygeekshome.info/lingogeek-free-offline-document-translator-windows/"),
            new Guide("Get the transcript of a YouTube video", "https://techygeekshome.info/new-browser-extensions-ai-chat-exporter-tab-session-saver-youtube-transcript/"),
            new Guide("Convert MKV to MP4", "https://techygeekshome.info/convert-mkv-to-mp4/"),
            new Guide("Better sound on video calls", "https://techygeekshome.info/webcam-microphone-video-call-quality/")
        },
        Credits = new[]
        {
            new Credit("Whisper.net", "MIT", "https://github.com/sandrohanea/whisper.net"),
            new Credit("whisper.cpp", "MIT", "https://github.com/ggerganov/whisper.cpp"),
            new Credit("Whisper models", "MIT (OpenAI)", "https://github.com/openai/whisper"),
            new Credit("sherpa-onnx", "Apache-2.0", "https://github.com/k2-fsa/sherpa-onnx"),
            new Credit("pyannote segmentation 3.0", "MIT (CNRS)", "https://huggingface.co/pyannote/segmentation-3.0"),
            new Credit("CAM++ speaker model", "Apache-2.0 (3D-Speaker)", "https://github.com/modelscope/3D-Speaker"),
            new Credit("ONNX Runtime", "MIT", "https://onnxruntime.ai"),
            new Credit("Avalonia", "MIT", "https://avaloniaui.net"),
            new Credit("ffmpeg", "Used as a separate program, never linked", "https://ffmpeg.org")
        }
    };
}
