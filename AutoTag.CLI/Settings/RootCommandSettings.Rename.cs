using AutoTag.Core.Config;
using AutoTag.Core.Files;

namespace AutoTag.CLI.Settings;

public partial class RootCommandSettings
{
    [CommandOption("--no-rename")]
    [Description("Disable file and subtitle renaming")]
    public bool? NoRename { get; init; }

    [CommandOption("--tv-pattern <pattern>")]
    [Description("Rename pattern for TV episodes")]
    public string? TVPattern { get; init; }

    [CommandOption("--movie-pattern <pattern>")]
    [Description("Rename pattern for movies")]
    public string? MoviePattern { get; init; }

    [CommandOption("--windows-safe")]
    [Description("Remove invalid Windows file name characters when renaming")]
    public bool? WindowsSafe { get; init; }

    [CommandOption("--rename-subs")]
    [Description("Rename subtitle files")]
    public bool? RenameSubs { get; init; }

    [CommandOption("--rename-ext <extension>")]
    [Description("Additional file extensions to include in renaming")]
    public string[]? RenameExtensions { get; init; }

    [CommandOption("--replace <replace=replacement>")]
    [Description("Replace <REPLACE> with <REPLACEMENT> in file names")]
    public IDictionary<string, string>? FileNameReplaces { get; init; }

    [CommandOption("--year")]
    [Description("Include year when renaming TV episodes")]
    public bool? Year { get; init; }

    [CommandOption("--remove-empty-folders")]
    [Description("Remove source folders after moving files if they are empty")]
    public bool? RemoveEmptyFolders { get; init; }

    [CommandOption("--ignore <filename>")]
    [Description("File names to ignore when finding files or checking if folders are empty")]
    public string[]? IgnoredFiles { get; init; }

    private void SetRenameOptions(AutoTagConfig config)
    {
        if (NoRename.HasValue)
        {
            config.RenameFiles = !NoRename.Value;
        }

        if (!string.IsNullOrEmpty(TVPattern))
        {
            config.TVRenamePattern = TVPattern;
        }

        if (!string.IsNullOrEmpty(MoviePattern))
        {
            config.MovieRenamePattern = MoviePattern;
        }

        if (WindowsSafe.HasValue)
        {
            config.WindowsSafe = WindowsSafe.Value;
        }

        if (RenameSubs.HasValue)
        {
            config.RenameSubtitles = RenameSubs.Value;
        }

        if (RenameExtensions?.Length > 0)
        {
            config.RenameExtensions = RenameExtensions
                .Select(e => (e.StartsWith('.') ? e : $".{e}").ToLower())
                .ToList();
        }

        if (FileNameReplaces != null && FileNameReplaces.Any())
        {
            config.FileNameReplaces = FileNameReplace.FromDictionary(FileNameReplaces);
        }

        if (Year.HasValue)
        {
            config.Year = Year.Value;
        }

        if (RemoveEmptyFolders.HasValue)
        {
            config.RemoveEmptyFolders = RemoveEmptyFolders.Value;
        }

        if (IgnoredFiles?.Length > 0)
        {
            config.IgnoredFiles = [.. IgnoredFiles.Select(IgnoredFile.Parse)];
        }
    }
}