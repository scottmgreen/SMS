//-----------------------------------------------------------------------
// <copyright file="HazardFileType.cs" company="SMS Safety Management System">
//     Author: SMS Development Team
//     Copyright (c) 2024 SMS Safety Management System. All rights reserved.
//     Description: Logical file types and extension mappings for hazard files.
// </copyright>
//-----------------------------------------------------------------------

namespace SMS_Domain.Enums;

/// <summary>
/// Logical file type for hazard files. Values are persisted in lowercase.
/// </summary>
public abstract class HazardFileType : BaseEnum<HazardFileType>
{
    protected HazardFileType(
        string value,
        string name,
        string description,
        IEnumerable<string> extensions,
        string mimeType,
        string icon,
        string iconColor)
        : base(value, name)
    {
        Description = description;
        Extensions = extensions.ToArray();
        MimeType = mimeType;
        Icon = icon;
        IconColor = iconColor;
    }

    public string Description { get; }
    public IReadOnlyCollection<string> Extensions { get; }
    public string MimeType { get; }
    public string Icon { get; }
    public string IconColor { get; }

    public static readonly HazardFileType Pdf = new PdfFileType();
    public static readonly HazardFileType Image = new ImageFileType();
    public static readonly HazardFileType Video = new VideoFileType();
    public static readonly HazardFileType Audio = new AudioFileType();
    public static readonly HazardFileType Document = new DocumentFileType();
    public static readonly HazardFileType Spreadsheet = new SpreadsheetFileType();
    public static readonly HazardFileType Text = new TextFileType();
    public static readonly HazardFileType Archive = new ArchiveFileType();
    public static readonly HazardFileType Other = new OtherFileType();

    private sealed class PdfFileType() : HazardFileType(
        "pdf", "PDF", "Portable document files.", [".pdf"], "application/pdf", "picture_as_pdf", "#d32f2f");

    private sealed class ImageFileType() : HazardFileType(
        "image", "Image", "Image files.", [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg"], "image/*", "image", "#388e3c");

    private sealed class VideoFileType() : HazardFileType(
        "video", "Video", "Video files.", [".mp4", ".avi", ".mov", ".wmv", ".flv", ".webm", ".mkv"], "video/*", "videocam", "#1976d2");

    private sealed class AudioFileType() : HazardFileType(
        "audio", "Audio", "Audio files.", [".mp3", ".wav", ".m4a", ".aac", ".ogg", ".wma"], "audio/*", "audiotrack", "#f57c00");

    private sealed class DocumentFileType() : HazardFileType(
        "document", "Document", "Document files.", [".doc", ".docx"], "application/octet-stream", "description", "#7b1fa2");

    private sealed class SpreadsheetFileType() : HazardFileType(
        "spreadsheet", "Spreadsheet", "Spreadsheet files.", [".xls", ".xlsx"], "application/octet-stream", "grid_on", "#388e3c");

    private sealed class TextFileType() : HazardFileType(
        "text", "Text", "Text and markup files.", [".txt", ".csv", ".log", ".xml", ".json", ".html", ".css", ".js", ".sql", ".md", ".rtf"], "text/plain", "text_snippet", "#616161");

    private sealed class ArchiveFileType() : HazardFileType(
        "archive", "Archive", "Compressed archive files.", [".zip", ".rar", ".7z"], "application/octet-stream", "archive", "#795548");

    private sealed class OtherFileType() : HazardFileType(
        "other", "Other", "Other supported file types.", [], "application/octet-stream", "insert_drive_file", "#757575");

    public static IEnumerable<HazardFileType> GetAllValues() =>
        typeof(HazardFileType)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(field => field.FieldType == typeof(HazardFileType))
            .Select(field => (HazardFileType)field.GetValue(null)!)
            .ToArray();

    public static HazardFileType? FromValueOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : GetAllValues().FirstOrDefault(type => string.Equals(type.Value, value.Trim(), StringComparison.OrdinalIgnoreCase));

    public static HazardFileType FromFileName(string? fileName)
    {
        var extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
        return GetAllValues().FirstOrDefault(type => type.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase)) ?? Other;
    }

    public static HazardFileType FromValueOrFileName(string? fileType, string? fileName) =>
        FromValueOrNull(fileType) ?? FromFileName(fileName);
}
