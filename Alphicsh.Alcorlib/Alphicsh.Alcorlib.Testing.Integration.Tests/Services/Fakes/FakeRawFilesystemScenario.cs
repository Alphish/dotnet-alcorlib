using System.Text;
using Alphicsh.Alcorlib.Services;
using Alphicsh.Alcorlib.Testing.Scenarios;

namespace Alphicsh.Alcorlib.Testing.Services.Fakes;

public class FakeRawFilesystemScenario : BaseScenario
{
    private string BasePath { get; }
    private IRawFilesystem Filesystem { get; }

    public FakeRawFilesystemScenario(ScenarioFixture scenarioFixture) : base(scenarioFixture)
    {
        // using the temp path to ensure a valid reference path
        // fake filesystem is in memory and performs no actual file writes
        // so specific placement doesn't matter, but having a valid full path still helps
        BasePath = Path.GetFullPath("FakeFilesystemTests", Path.GetTempPath());
        Filesystem = scenarioFixture.TryGetValue<IRawFilesystem>("FILESYSTEM", out var result) ? result! : default!;
    }

    [ScenarioSetup]
    public void Setup_PrepareSystem()
    {
        var filesystem = new FakeRawFilesystem();
        filesystem.WriteFileText(Path.GetFullPath("Sub/stub.txt", BasePath), "Hello");
        ScenarioFixture.SetValue("FILESYSTEM", filesystem);
    }

    // ----------------
    // Directory checks
    // ----------------

    [ScenarioStep(01)]
    public void Step01a_ShouldFindOwnDirectory()
    {
        var path = BasePath;
        Assert.True(Filesystem.HasDirectoryAt(path));
        Assert.False(Filesystem.HasFileAt(path));
        Assert.True(Filesystem.HasItemAt(path));
    }

    [ScenarioStep(01)]
    public void Step01b_ShouldFindSubDirectoryViaRelativePath()
    {
        var path = Path.GetFullPath("Sub", BasePath);
        Assert.True(Filesystem.HasDirectoryAt(path));
        Assert.False(Filesystem.HasFileAt(path));
        Assert.True(Filesystem.HasItemAt(path));
    }

    [ScenarioStep(01)]
    public void Step01c_ShouldFailToFindMissingDirectory()
    {
        var path = Path.GetFullPath("Missing", BasePath);
        Assert.False(Filesystem.HasDirectoryAt(path));
        Assert.False(Filesystem.HasFileAt(path));
        Assert.False(Filesystem.HasItemAt(path));
    }

    // --------------------
    // File writing/reading
    // --------------------

    [ScenarioStep(02)]
    public void Step02a_ShouldCreateFileWithDefaultEncodingText()
    {
        var filePath = Path.GetFullPath("example_a.txt", BasePath);
        Assert.False(Filesystem.HasFileAt(filePath));
        Assert.False(Filesystem.HasItemAt(filePath));

        Filesystem.WriteFileText(filePath, "Lorem ipsum");

        Assert.Equal("Lorem ipsum", Filesystem.ReadFileText(filePath));

        Assert.False(Filesystem.HasDirectoryAt(filePath));
        Assert.True(Filesystem.HasFileAt(filePath));
        Assert.True(Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public void Step02b_ShouldCreateFileWithUtf32EncodingText()
    {
        var filePath = Path.GetFullPath("example_b.txt", BasePath);
        Assert.False(Filesystem.HasFileAt(filePath));
        Assert.False(Filesystem.HasItemAt(filePath));

        Filesystem.WriteFileText(filePath, "Lorem ipsum 32", Encoding.UTF32);

        Assert.Equal("Lorem ipsum 32", Filesystem.ReadFileText(filePath, Encoding.UTF32));

        // ensuring a different encoding makes a difference
        Assert.NotEqual("Lorem ipsum 32", Filesystem.ReadFileText(filePath, Encoding.Unicode));

        Assert.False(Filesystem.HasDirectoryAt(filePath));
        Assert.True(Filesystem.HasFileAt(filePath));
        Assert.True(Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public void Step02c_ShouldCreateFileWithDefaultEncodingLines()
    {
        var filePath = Path.GetFullPath("example_c.txt", BasePath);
        Assert.False(Filesystem.HasFileAt(filePath));
        Assert.False(Filesystem.HasItemAt(filePath));

        Filesystem.WriteFileLines(filePath, ["Lorem", "Ipsum"]);

        Assert.Equal(["Lorem", "Ipsum"], Filesystem.ReadFileLines(filePath));

        Assert.False(Filesystem.HasDirectoryAt(filePath));
        Assert.True(Filesystem.HasFileAt(filePath));
        Assert.True(Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public void Step02d_ShouldCreateFileWithUtf32EncodingLines()
    {
        var filePath = Path.GetFullPath("example_d.txt", BasePath);
        Assert.False(Filesystem.HasFileAt(filePath));
        Assert.False(Filesystem.HasItemAt(filePath));

        Filesystem.WriteFileLines(filePath, ["Lorem", "Ipsum", "32"], Encoding.UTF32);

        Assert.Equal(["Lorem", "Ipsum", "32"], Filesystem.ReadFileLines(filePath, Encoding.UTF32));

        // ensuring a different encoding makes a difference
        Assert.NotEqual(["Lorem", "Ipsum", "32"], Filesystem.ReadFileLines(filePath, Encoding.Unicode));

        Assert.False(Filesystem.HasDirectoryAt(filePath));
        Assert.True(Filesystem.HasFileAt(filePath));
        Assert.True(Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public void Step02e_ShouldCreateFileWithBytes()
    {
        var filePath = Path.GetFullPath("example_e.dat", BasePath);
        Assert.False(Filesystem.HasFileAt(filePath));
        Assert.False(Filesystem.HasItemAt(filePath));

        Filesystem.WriteFileBytes(filePath, [12, 34, 56, 78]);

        Assert.Equal([12, 34, 56, 78], Filesystem.ReadFileBytes(filePath));

        Assert.False(Filesystem.HasDirectoryAt(filePath));
        Assert.True(Filesystem.HasFileAt(filePath));
        Assert.True(Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public void Step02f_ShouldFailToCreateFileAtDirectory()
    {
        var filePath = Path.GetFullPath("Sub", BasePath);
        Assert.True(Filesystem.HasDirectoryAt(filePath));
        Assert.Throws<UnauthorizedAccessException>(() => Filesystem.WriteFileBytes(filePath, [12, 34, 56, 78]));
    }

    [ScenarioStep(02)]
    public void Step02g_ShouldReadLinesWithoutFinalBlankItem()
    {
        var filePath = Path.GetFullPath("example_g.txt", BasePath);
        Assert.False(Filesystem.HasFileAt(filePath));
        Assert.False(Filesystem.HasItemAt(filePath));

        Filesystem.WriteFileText(filePath, "Lorem\n\nIpsum\n\n");

        // a simple split would have two blank items at the end
        // but it has only one
        Assert.Equal(["Lorem", "", "Ipsum", ""], Filesystem.ReadFileLines(filePath));
    }

    // -----------
    // Moving file
    // -----------

    [ScenarioStep(03)]
    public void Step03_ShouldMoveFileToEmptyLocationWithoutOverwrite()
    {
        var oldPath = Path.GetFullPath("example_a.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_a.txt", BasePath);
        Assert.True(Filesystem.HasFileAt(oldPath));
        Assert.False(Filesystem.HasFileAt(newPath));

        Filesystem.MoveFile(oldPath, newPath, false);

        Assert.False(Filesystem.HasFileAt(oldPath));
        Assert.True(Filesystem.HasFileAt(newPath));
        Assert.Equal("Lorem ipsum", Filesystem.ReadFileText(newPath));
    }

    [ScenarioStep(04)]
    public void Step04a_ShouldFailToMoveFileToOccupiedLocationWithoutOverwrite()
    {
        var oldPath = Path.GetFullPath("example_b.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_a.txt", BasePath);
        Assert.True(Filesystem.HasFileAt(oldPath));
        Assert.True(Filesystem.HasFileAt(newPath));

        Assert.Throws<IOException>(() => Filesystem.MoveFile(oldPath, newPath, false));
    }

    [ScenarioStep(04)]
    public void Step04b_ShouldFailToMoveFileToDirectory()
    {
        var oldPath = Path.GetFullPath("example_b.txt", BasePath);
        var newPath = Path.GetFullPath("Sub", BasePath);
        Assert.True(Filesystem.HasFileAt(oldPath));
        Assert.True(Filesystem.HasDirectoryAt(newPath));

        Assert.Throws<IOException>(() => Filesystem.MoveFile(oldPath, newPath, true));
    }

    [ScenarioStep(04)]
    public void Step04c_ShouldFailToMoveNonExistentFile()
    {
        var oldPath = Path.GetFullPath("example_z.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_z.txt", BasePath);
        Assert.False(Filesystem.HasFileAt(oldPath));
        Assert.False(Filesystem.HasFileAt(newPath));

        Assert.Throws<FileNotFoundException>(() => Filesystem.MoveFile(oldPath, newPath, true));
    }

    [ScenarioStep(05)]
    public void Step05_ShouldMoveFileToOccupiedLocationWithOverwrite()
    {
        var oldPath = Path.GetFullPath("example_b.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_a.txt", BasePath);
        Assert.True(Filesystem.HasFileAt(oldPath));
        Assert.True(Filesystem.HasFileAt(newPath));

        Filesystem.MoveFile(oldPath, newPath, true);
        Assert.False(Filesystem.HasFileAt(oldPath));
        Assert.True(Filesystem.HasFileAt(newPath));
        Assert.Equal("Lorem ipsum 32", Filesystem.ReadFileText(newPath, Encoding.UTF32));
    }

    // ------------
    // Copying file
    // ------------

    [ScenarioStep(06)]
    public void Step06_ShouldCopyFileToEmptyLocationWithoutOverwrite()
    {
        var sourcePath = Path.GetFullPath("example_c.txt", BasePath);
        var destPath = Path.GetFullPath("Sub/example_c.txt", BasePath);
        Assert.True(Filesystem.HasFileAt(sourcePath));
        Assert.False(Filesystem.HasFileAt(destPath));

        Filesystem.CopyFile(sourcePath, destPath, false);

        Assert.True(Filesystem.HasFileAt(sourcePath));
        Assert.Equal(["Lorem", "Ipsum"], Filesystem.ReadFileLines(sourcePath));
        Assert.True(Filesystem.HasFileAt(destPath));
        Assert.Equal(["Lorem", "Ipsum"], Filesystem.ReadFileLines(destPath));
    }

    [ScenarioStep(07)]
    public void Step07a_ShouldFailToCopyFileToOccupiedLocationWithoutOverwrite()
    {
        var sourcePath = Path.GetFullPath("example_d.txt", BasePath);
        var destPath = Path.GetFullPath("Sub/example_c.txt", BasePath);
        Assert.True(Filesystem.HasFileAt(sourcePath));
        Assert.True(Filesystem.HasFileAt(destPath));

        Assert.Throws<IOException>(() => Filesystem.CopyFile(sourcePath, destPath, false));
    }

    [ScenarioStep(07)]
    public void Step07b_ShouldFailToCopyFileToDirectory()
    {
        var sourcePath = Path.GetFullPath("example_d.txt", BasePath);
        var destPath = Path.GetFullPath("Sub", BasePath);
        Assert.True(Filesystem.HasFileAt(sourcePath));
        Assert.True(Filesystem.HasDirectoryAt(destPath));

        Assert.Throws<IOException>(() => Filesystem.CopyFile(sourcePath, destPath, false));
    }

    [ScenarioStep(07)]
    public void Step07c_ShouldFailToCopyNonExistentFile()
    {
        var oldPath = Path.GetFullPath("example_z.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_z.txt", BasePath);
        Assert.False(Filesystem.HasFileAt(oldPath));
        Assert.False(Filesystem.HasFileAt(newPath));

        Assert.Throws<FileNotFoundException>(() => Filesystem.CopyFile(oldPath, newPath, true));
    }

    [ScenarioStep(08)]
    public void Step08_ShouldCopyFileToOccupiedLocationWithOverwrite()
    {
        var sourcePath = Path.GetFullPath("example_d.txt", BasePath);
        var destPath = Path.GetFullPath("Sub/example_c.txt", BasePath);
        Assert.True(Filesystem.HasFileAt(sourcePath));
        Assert.True(Filesystem.HasFileAt(destPath));

        Filesystem.CopyFile(sourcePath, destPath, true);
        Assert.True(Filesystem.HasFileAt(sourcePath));
        Assert.Equal(["Lorem", "Ipsum", "32"], Filesystem.ReadFileLines(sourcePath, Encoding.UTF32));
        Assert.True(Filesystem.HasFileAt(destPath));
        Assert.Equal(["Lorem", "Ipsum", "32"], Filesystem.ReadFileLines(destPath, Encoding.UTF32));
    }

    // -------------
    // Deleting file
    // -------------

    [ScenarioStep(09)]
    public void Step09a_ShouldDeleteExistingFile()
    {
        var filePath = Path.GetFullPath("example_e.dat", BasePath);
        Assert.True(Filesystem.HasFileAt(filePath));
        Filesystem.DeleteFile(filePath);
        Assert.False(Filesystem.HasFileAt(filePath));
    }

    [ScenarioStep(09)]
    public void Step09b_ShouldFailToDeleteDirectory()
    {
        var filePath = Path.GetFullPath("Sub", BasePath);
        Assert.True(Filesystem.HasDirectoryAt(filePath));
        Assert.Throws<UnauthorizedAccessException>(() => Filesystem.DeleteFile(filePath));
    }
}
