using AutoTag.Core.Files.Parsing;

namespace AutoTag.Core.Files;

public record TaggingFile
{
    public required string Path { get; init; }
    public List<AdditionalFile> AdditionalPaths { get; init; } = [];
    public bool Taggable { get; init; } = true;
    public bool Success { get; set; } = true;
    public bool HasWarnings { get; set; }
    public List<string> Errors { get; } = [];

    public ParsedTVFileName? TVDetails { get; init; }
    public ParsedMovieFileName? MovieDetails { get; init; }
}