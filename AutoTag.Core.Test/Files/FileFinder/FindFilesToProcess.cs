using AutoTag.Core.Config;
using AutoTag.Core.Files;
using AutoTag.Core.Files.Parsing;
using AutoTag.Core.Test.Helpers;
using AwesomeAssertions.Execution;

namespace AutoTag.Core.Test.Files.FileFinder;

public class FindFilesToProcess
{
    [Fact]
    public void Should_FindCommonVideoContainers_AndOnlyTagKnownSafeFormats()
    {
        var (fs, root) = new MockFileSystemBuilder()
            .WithFile("episode.AVI")
            .WithFile("movie.mkv")
            .WithFile("clip.mov")
            .WithFile("notes.txt")
            .WithDirectory("Nested", d => d.WithFile("nested.mp4"))
            .Build();

        var finder = new Core.Files.FileFinder(
            new AutoTagConfig { RenameSubtitles = false },
            fs,
            new Mock<IUserInterface>().Object,
            new Mock<IFileNameParser>().Object
        );

        var result = finder.FindFilesToProcess([root]);

        result.Should().ContainSingle(file => file.Path.EndsWith("episode.AVI") && !file.Taggable);
        result.Should().ContainSingle(file => file.Path.EndsWith("movie.mkv") && file.Taggable);
        result.Should().ContainSingle(file => file.Path.EndsWith("clip.mov") && !file.Taggable);
        result.Should().ContainSingle(file => file.Path.EndsWith("nested.mp4") && file.Taggable);
        result.Should().NotContain(file => file.Path.EndsWith("notes.txt"));
    }

    [Fact]
    public void Should_GroupVideoAndAdditionalFilesWithSameParsedDetails()
    {
        var (fs, root) = new MockFileSystemBuilder()
            .WithFile("Title S01E02.mkv")
            .WithFile("Title S01E02 ENG.ass")
            .WithFile("Title S01E02.ass")
            .WithFile("Title S01E02.nfo")
            .WithDirectory("Movie", d => d.WithFile("Title.mp4").WithFile("Title.srt"))
            .WithFile("Unknown1.mp4")
            .WithFile("Unknown2.srt")
            .WithFile("Unknown.JPG")
            .WithFile("Unknown.png")
            .Build();

        var mockParser = new Mock<IFileNameParser>();
        mockParser.Setup(m => m.ParseFileName(It.Is<string>(s => s.Contains("Title S01E02"))))
            .Returns((new ParsedTVFileName("Title", null, 1, 2, null, null), new ParsedMovieFileName("Title", null)));

        mockParser.Setup(m => m.ParseFileName(It.Is<string>(s => s.Contains("Title."))))
            .Returns((null, new ParsedMovieFileName("Title", null)));

        mockParser.Setup(m => m.ParseFileName(It.Is<string>(s => s.Contains("Unknown"))))
            .Returns((null, null));

        var finder = new Core.Files.FileFinder(
            new AutoTagConfig { RenameSubtitles = true, RenameExtensions = [".nfo", ".jpg"], IgnoredFiles = [] },
            fs,
            new Mock<IUserInterface>().Object,
            mockParser.Object
        );

        var result = finder.FindFilesToProcess([root]);

        result.Should().ContainSingle(f => f.Path.EndsWith("Title S01E02.mkv")
            && f.AdditionalPaths.Any(s => s.Path.EndsWith("Title S01E02 ENG.ass") && s.Subtitle)
            && f.AdditionalPaths.Any(s => s.Path.EndsWith("Title S01E02.ass") && s.Subtitle)
            && f.AdditionalPaths.Any(s => s.Path.EndsWith("Title S01E02.nfo") && !s.Subtitle)
        );

        result.Should().ContainSingle(f => f.Path.EndsWith("Title.mp4")
            && f.AdditionalPaths.Any(s => s.Path.EndsWith("Title.srt") && s.Subtitle));

        result.Should().ContainSingle(f => f.Path.EndsWith("Unknown1.mp4") && f.AdditionalPaths.Count == 0);
        result.Should().ContainSingle(f => f.Path.EndsWith("Unknown2.srt") && f.AdditionalPaths.Count == 0);
        result.Should().ContainSingle(f => f.Path.EndsWith("Unknown.JPG") && f.AdditionalPaths.Count == 0);

        result.Should().NotContain(f => f.Path.EndsWith("Unknown.png"));
    }

    [Fact]
    public void Should_IgnoreFilesAndFoldersMatchingIgnoredFiles()
    {
        var (fs, root) = new MockFileSystemBuilder()
            .WithFile("Title S01E02.mkv")
            .WithFile("Title S01E02.txt")
            .WithFile("Title S01E02.nfo")
            .WithDirectory("Movie",
                d => d.WithFile("Title.mp4").WithDirectory("Sample", d2 => d2.WithFile("Movie Sample.mp4")))
            .WithFile("sample.mp4")
            .WithFile("ignore.mkv")
            .WithFile("ignore.mp4")
            .Build();

        var mockParser = new Mock<IFileNameParser>();
        mockParser.Setup(m => m.ParseFileName(It.Is<string>(s => s.Contains("Title S01E02"))))
            .Returns((new ParsedTVFileName("Title", null, 1, 2, null, null), new ParsedMovieFileName("Title", null)));

        mockParser.Setup(m => m.ParseFileName(It.Is<string>(s => s.Contains("Title."))))
            .Returns((null, new ParsedMovieFileName("Title", null)));

        var finder = new Core.Files.FileFinder(
            new AutoTagConfig
            {
                RenameSubtitles = true,
                IgnoredFiles =
                [
                    IgnoredFile.Parse("*.txt"),
                    IgnoredFile.Parse("*.nfo"),
                    IgnoredFile.Parse("sample.*"),
                    IgnoredFile.Parse("ignore.mkv")
                ]
            },
            fs,
            new Mock<IUserInterface>().Object,
            mockParser.Object
        );

        var result = finder.FindFilesToProcess([root]);

        using (new AssertionScope())
        {
            result.Should().NotContain(f => f.Path.EndsWith("Movie Sample.mp4"));
            result.Should().NotContain(f => f.Path.EndsWith("sample.mp4"));
            result.Should().NotContain(f => f.Path.EndsWith(".txt"));
            result.Should().NotContain(f => f.Path.EndsWith(".nfo"));
            result.Should().NotContain(f => f.Path.EndsWith("ignore.mkv"));

            result.Should().Contain(f => f.Path.EndsWith("Title S01E02.mkv"));
            result.Should().Contain(f => f.Path.EndsWith("Title.mp4"));
            result.Should().Contain(f => f.Path.EndsWith("ignore.mp4"));
        }
    }
}