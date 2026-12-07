namespace SunamoFileSystem.Tests;

/// <summary>
/// Tests of path conversion and series folders.
/// </summary>
public class FSPathChangeTests
{
    /// <summary>
    /// Slash converts only the separators.
    /// </summary>
    [Fact]
    public void SlashConvertsSeparatorsOnly()
    {
        Assert.Equal("a/b/\"c\"", FS.Slash("a\\b\\\"c\"", true));
        Assert.Equal(@"a\b", FS.Slash("a/b", false));
    }

    /// <summary>
    /// ChangeExtension keeps the slashes and the casing of URLs and relative paths.
    /// </summary>
    [Fact]
    public void ChangeExtensionKeepsUrl()
    {
        Assert.Equal("https://example.com/a/b.png", FS.ChangeExtension("https://example.com/a/b.jpg", ".png", false));
        Assert.Equal("./dir/file", FS.ChangeExtension("./dir/file.ts", "", false));
    }

    /// <summary>
    /// A series folder is added without deleting the existing content.
    /// </summary>
    [Fact]
    public void SeriesFolderIsAddedAndNothingDeleted()
    {
        var root = Path.Combine(Path.GetTempPath(), "sunamofs-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "3"));
            File.WriteAllText(Path.Combine(root, "keep.txt"), "x");

            Assert.Equal(4, FS.DeleteSerieDirectoryOrCreateNew(root));
            Assert.True(Directory.Exists(Path.Combine(root, "4")));
            Assert.True(File.Exists(Path.Combine(root, "keep.txt")));
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}
