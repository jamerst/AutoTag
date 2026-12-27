namespace AutoTag.Core.Files;

public class IgnoredFile
{
    private IgnoredFile()
    {
    }

    private string? FileName { get; set; }

    private string? Extension { get; set; }

    public static IgnoredFile Parse(string name)
    {
        var result = new IgnoredFile();

        var split = name.Split('.', 2, StringSplitOptions.TrimEntries);

        if (split[0] != "*")
        {
            result.FileName = split[0];
        }

        var extension = split.ElementAtOrDefault(1);
        if (extension is not null and not "*")
        {
            result.Extension = $".{extension}";
        }

        return result;
    }

    public bool IsIgnored(FileSystemInfo info) =>
        (FileName is null || Path.GetFileNameWithoutExtension(info.Name)
            .Equals(FileName, StringComparison.OrdinalIgnoreCase))
        && (Extension is null || info.Extension.Equals(Extension, StringComparison.OrdinalIgnoreCase));

    public override string ToString() => $"{FileName ?? "*"}{Extension ?? ".*"}";

    public override bool Equals(object? obj) =>
        obj is IgnoredFile i && i.FileName == FileName && i.Extension == Extension;

    public override int GetHashCode() => HashCode.Combine(FileName, Extension);
}