using SixLabors.ImageSharp;
using Xabe.FFmpeg;
using Xabe.FFmpeg.Downloader;

namespace Converter;

// TODO add documents, archieves, text(ini to json, etc) conversions

public static class Converter
{
    private static readonly Exception? _ffmpegError;

    private static Dictionary<string, List<string>>? _supportedConversions = null;
    public static Dictionary<string, List<string>> SupportedConversions => _supportedConversions ??= MergedWith(_ffmpegSupported, _imageSharpConversions, distinct: true);

    static Converter()
    {
        try
        {
            FFmpegDownloader.GetLatestVersion(FFmpegVersion.Official).GetAwaiter().GetResult();
            _ffmpegError = null;
        }
        catch (Exception ex)
        {
            _ffmpegError = ex;
        }
    }

    public static void Convert(string inputPath, string outputPath)
    {
        ArgumentException.ThrowIfNullOrEmpty(inputPath);
        ArgumentException.ThrowIfNullOrEmpty(outputPath);

        if (!File.Exists(inputPath)) throw new FileNotFoundException($"File {inputPath} is not found");

        string? extensionFrom = Path.GetExtension(inputPath)[1..];
        string? extensionTo = Path.GetExtension(outputPath)[1..];

        if (string.IsNullOrEmpty(extensionFrom))
            throw new NotSupportedException($"Format '{extensionFrom ?? string.Empty}' is not supported");

        if (string.IsNullOrEmpty(extensionTo))
            throw new NotSupportedException($"Format is empty");

        if (_ffmpegSupported.TryGetValue(extensionFrom, out List<string>? ffmpegValue) && ffmpegValue.Contains(extensionTo))
        {
            FFmpegConvert(inputPath, outputPath).GetAwaiter().GetResult();
        }
        else if (_imageSharpConversions.TryGetValue(extensionFrom, out List<string>? imageSharpValue) && imageSharpValue.Contains(extensionTo))
        {
            ImageSharpConvert(inputPath, outputPath).GetAwaiter().GetResult();
        }
        else
        {
            throw new NotSupportedException($"Conversion from '{extensionFrom}' to '{extensionTo}' is not supported");
        }
    }

    private static async Task FFmpegConvert(string inputPath, string outputPath)
    {
        if (_ffmpegError is not null) throw _ffmpegError!;

        var conversion = await FFmpeg.Conversions.FromSnippet.Convert(inputPath, outputPath);

        await conversion.Start();
    }

    private static async Task ImageSharpConvert(string inputPath, string outputPath)
    {
        using var image = Image.Load(inputPath);

        image.Save(outputPath);
    }

    #region SupportedConversions

    private static readonly Dictionary<string, List<string>> _ffmpegSupported = new()
    {
        ["wav"] = ["mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["mp3"] = ["wav", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["flac"] = ["wav", "mp3", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["ogg"] = ["wav", "mp3", "flac", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["opus"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "wma", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["aac"] = ["wav", "mp3", "flac", "ogg", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["m4a"] = ["wav", "mp3", "flac", "ogg", "aac", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["wma"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "alac", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["ac3"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "dts", "amr", "au", "aiff", "pcm"],
        ["dts"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "amr", "au", "aiff", "pcm"],
        ["amr"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "au", "aiff", "pcm"],
        ["aiff"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "pcm"],
        ["alac"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "ac3", "dts", "amr", "au", "aiff", "pcm"],
        ["au"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "aiff", "pcm"],
        ["pcm"] = ["wav", "mp3", "flac", "ogg", "aac", "m4a", "opus", "wma", "alac", "ac3", "dts", "amr", "au", "aiff"],

        ["mp4"] = ["mkv", "mov", "avi", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["mkv"] = ["mp4", "mov", "avi", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["mov"] = ["mp4", "mkv", "avi", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["avi"] = ["mp4", "mkv", "mov", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["flv"] = ["mp4", "mkv", "mov", "avi", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["webm"] = ["mp4", "mkv", "mov", "avi", "flv", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["mpeg"] = ["mp4", "mkv", "mov", "avi", "flv", "webm", "mpg", "ts", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["ts"] = ["mp4", "mkv", "mov", "avi", "flv", "webm", "mpeg", "mpg", "3gp", "ogv", "wmv", "asf", "m4v"],
        ["3gp"] = ["mp4", "mkv", "mov", "avi", "flv", "webm", "mpeg", "mpg", "ts", "ogv", "wmv", "asf", "m4v"],
        ["ogv"] = ["mp4", "mkv", "mov", "avi", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "wmv", "asf", "m4v"],
        ["wmv"] = ["mp4", "mkv", "mov", "avi", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "asf", "m4v"],
        ["asf"] = ["mp4", "mkv", "mov", "avi", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "m4v"],
        ["m4v"] = ["mp4", "mkv", "mov", "avi", "flv", "webm", "mpeg", "mpg", "ts", "3gp", "ogv", "wmv", "asf"],

        ["srt"] = ["ass", "sub", "ssa", "vtt", "txt"],
        ["ass"] = ["srt", "sub", "ssa", "vtt", "txt"],
        ["ssa"] = ["srt", "sub", "ass", "vtt", "txt"],
        ["sub"] = ["srt", "ass", "ssa", "vtt", "txt"],
        ["vtt"] = ["srt", "ass", "ssa", "sub", "txt"],
        ["txt"] = ["srt", "ass", "ssa", "sub", "vtt"]
    };

    private static readonly Dictionary<string, List<string>> _imageSharpConversions = new()
    {
        ["bmp"] = ["gif", "jpeg", "pbm", "png", "tiff", "tga", "webp", "qoi"],
        ["gif"] = ["bmp", "jpeg", "pbm", "png", "tiff", "tga", "webp", "qoi"],
        ["jpeg"] = ["bmp", "gif", "pbm", "png", "tiff", "tga", "webp", "qoi"],
        ["pbm"] = ["bmp", "gif", "jpeg", "png", "tiff", "tga", "webp", "qoi"],
        ["png"] = ["bmp", "gif", "jpeg", "pbm", "tiff", "tga", "webp", "qoi"],
        ["tiff"] = ["bmp", "gif", "jpeg", "pbm", "png", "tga", "webp", "qoi"],
        ["tga"] = ["bmp", "gif", "jpeg", "pbm", "png", "tiff", "webp", "qoi"],
        ["webp"] = ["bmp", "gif", "jpeg", "pbm", "png", "tiff", "tga", "qoi"],
        ["qoi"] = ["bmp", "gif", "jpeg", "pbm", "png", "tiff", "tga", "webp"]
    };

    #endregion

    #region Helpers

    public static Dictionary<string, List<string>> MergedWith(
        Dictionary<string, List<string>> first,
        Dictionary<string, List<string>> second,
        bool distinct = false)
    {
        var merged = first
            .Concat(second)
            .GroupBy(p => p.Key)
            .ToDictionary(
                g => g.Key,
                g => distinct
                    ? g.SelectMany(p => p.Value).Distinct().ToList()
                    : g.SelectMany(p => p.Value).ToList()
            );

        return merged;
    }

    #endregion
}
