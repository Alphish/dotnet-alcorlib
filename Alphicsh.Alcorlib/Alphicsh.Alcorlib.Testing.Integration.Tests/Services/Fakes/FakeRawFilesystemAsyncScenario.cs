using System.Text;
using Alphicsh.Alcorlib.Services;
using Alphicsh.Alcorlib.Testing.Scenarios;

namespace Alphicsh.Alcorlib.Testing.Services.Fakes;

public class FakeRawFilesystemAsyncScenario : BaseScenario
{
    private string BasePath { get; }
    private IRawFilesystemAsync Filesystem { get; }

    public FakeRawFilesystemAsyncScenario(ScenarioFixture scenarioFixture) : base(scenarioFixture)
    {
        // using the temp path to ensure a valid reference path
        // fake filesystem is in memory and performs no actual file writes
        // so specific placement doesn't matter, but having a valid full path still helps
        BasePath = Path.GetFullPath("FakeFilesystemAsyncTests", Path.GetTempPath());
        Filesystem = scenarioFixture.TryGetValue<IRawFilesystemAsync>("FILESYSTEM", out var result) ? result! : default!;
    }

    [ScenarioSetup]
    public async Task Setup_PrepareSystem()
    {
        var filesystem = new FakeRawFilesystemAsync();
        await filesystem.WriteFileText(Path.GetFullPath("Sub/stub.txt", BasePath), "Hello");
        ScenarioFixture.SetValue("FILESYSTEM", filesystem);
    }

    // ----------------
    // Directory checks
    // ----------------

    [ScenarioStep(01)]
    public async Task Step01a_ShouldFindOwnDirectory()
    {
        var path = BasePath;
        Assert.True(await Filesystem.HasDirectoryAt(path));
        Assert.False(await Filesystem.HasFileAt(path));
        Assert.True(await Filesystem.HasItemAt(path));
    }

    [ScenarioStep(01)]
    public async Task Step01b_ShouldFindSubDirectoryViaRelativePath()
    {
        var path = Path.GetFullPath("Sub", BasePath);
        Assert.True(await Filesystem.HasDirectoryAt(path));
        Assert.False(await Filesystem.HasFileAt(path));
        Assert.True(await Filesystem.HasItemAt(path));
    }

    [ScenarioStep(01)]
    public async Task Step01c_ShouldFailToFindMissingDirectory()
    {
        var path = Path.GetFullPath("Missing", BasePath);
        Assert.False(await Filesystem.HasDirectoryAt(path));
        Assert.False(await Filesystem.HasFileAt(path));
        Assert.False(await Filesystem.HasItemAt(path));
    }

    // --------------------
    // File writing/reading
    // --------------------

    [ScenarioStep(02)]
    public async Task Step02a_ShouldCreateFileWithDefaultEncodingText()
    {
        var filePath = Path.GetFullPath("example_a.txt", BasePath);
        Assert.False(await Filesystem.HasFileAt(filePath));
        Assert.False(await Filesystem.HasItemAt(filePath));

        await Filesystem.WriteFileText(filePath, "Lorem ipsum");

        Assert.Equal("Lorem ipsum", await Filesystem.ReadFileText(filePath));

        Assert.False(await Filesystem.HasDirectoryAt(filePath));
        Assert.True(await Filesystem.HasFileAt(filePath));
        Assert.True(await Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public async Task Step02b_ShouldCreateFileWithUtf32EncodingText()
    {
        var filePath = Path.GetFullPath("example_b.txt", BasePath);
        Assert.False(await Filesystem.HasFileAt(filePath));
        Assert.False(await Filesystem.HasItemAt(filePath));

        await Filesystem.WriteFileText(filePath, "Lorem ipsum 32", Encoding.UTF32);

        Assert.Equal("Lorem ipsum 32", await Filesystem.ReadFileText(filePath, Encoding.UTF32));

        // ensuring a different encoding makes a difference
        Assert.NotEqual("Lorem ipsum 32", await Filesystem.ReadFileText(filePath, Encoding.Unicode));

        Assert.False(await Filesystem.HasDirectoryAt(filePath));
        Assert.True(await Filesystem.HasFileAt(filePath));
        Assert.True(await Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public async Task Step02c_ShouldCreateFileWithDefaultEncodingLines()
    {
        var filePath = Path.GetFullPath("example_c.txt", BasePath);
        Assert.False(await Filesystem.HasFileAt(filePath));
        Assert.False(await Filesystem.HasItemAt(filePath));

        await Filesystem.WriteFileLines(filePath, ["Lorem", "Ipsum"]);

        Assert.Equal(["Lorem", "Ipsum"], await Filesystem.ReadFileLines(filePath));

        Assert.False(await Filesystem.HasDirectoryAt(filePath));
        Assert.True(await Filesystem.HasFileAt(filePath));
        Assert.True(await Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public async Task Step02d_ShouldCreateFileWithUtf32EncodingLines()
    {
        var filePath = Path.GetFullPath("example_d.txt", BasePath);
        Assert.False(await Filesystem.HasFileAt(filePath));
        Assert.False(await Filesystem.HasItemAt(filePath));

        await Filesystem.WriteFileLines(filePath, ["Lorem", "Ipsum", "32"], Encoding.UTF32);

        Assert.Equal(["Lorem", "Ipsum", "32"], await Filesystem.ReadFileLines(filePath, Encoding.UTF32));

        // ensuring a different encoding makes a difference
        Assert.NotEqual(["Lorem", "Ipsum", "32"], await Filesystem.ReadFileLines(filePath, Encoding.Unicode));

        Assert.False(await Filesystem.HasDirectoryAt(filePath));
        Assert.True(await Filesystem.HasFileAt(filePath));
        Assert.True(await Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public async Task Step02e_ShouldCreateFileWithBytes()
    {
        var filePath = Path.GetFullPath("example_e.dat", BasePath);
        Assert.False(await Filesystem.HasFileAt(filePath));
        Assert.False(await Filesystem.HasItemAt(filePath));

        await Filesystem.WriteFileBytes(filePath, [12, 34, 56, 78]);

        Assert.Equal([12, 34, 56, 78], await Filesystem.ReadFileBytes(filePath));

        Assert.False(await Filesystem.HasDirectoryAt(filePath));
        Assert.True(await Filesystem.HasFileAt(filePath));
        Assert.True(await Filesystem.HasItemAt(filePath));
    }

    [ScenarioStep(02)]
    public async Task Step02f_ShouldFailToCreateFileAtDirectory()
    {
        var filePath = Path.GetFullPath("Sub", BasePath);
        Assert.True(await Filesystem.HasDirectoryAt(filePath));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Filesystem.WriteFileBytes(filePath, [12, 34, 56, 78]));
    }

    [ScenarioStep(02)]
    public async Task Step02g_ShouldReadLinesWithoutFinalBlankItem()
    {
        var filePath = Path.GetFullPath("example_g.txt", BasePath);
        Assert.False(await Filesystem.HasFileAt(filePath));
        Assert.False(await Filesystem.HasItemAt(filePath));

        await Filesystem.WriteFileText(filePath, "Lorem\n\nIpsum\n\n");

        // a simple split would have two blank items at the end
        // but it has only one
        Assert.Equal(["Lorem", "", "Ipsum", ""], await Filesystem.ReadFileLines(filePath));
    }

    // -----------
    // Moving file
    // -----------

    [ScenarioStep(03)]
    public async Task Step03_ShouldMoveFileToEmptyLocationWithoutOverwrite()
    {
        var oldPath = Path.GetFullPath("example_a.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_a.txt", BasePath);
        Assert.True(await Filesystem.HasFileAt(oldPath));
        Assert.False(await Filesystem.HasFileAt(newPath));

        await Filesystem.MoveFile(oldPath, newPath, false);

        Assert.False(await Filesystem.HasFileAt(oldPath));
        Assert.True(await Filesystem.HasFileAt(newPath));
        Assert.Equal("Lorem ipsum", await Filesystem.ReadFileText(newPath));
    }

    [ScenarioStep(04)]
    public async Task Step04a_ShouldFailToMoveFileToOccupiedLocationWithoutOverwrite()
    {
        var oldPath = Path.GetFullPath("example_b.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_a.txt", BasePath);
        Assert.True(await Filesystem.HasFileAt(oldPath));
        Assert.True(await Filesystem.HasFileAt(newPath));

        await Assert.ThrowsAsync<IOException>(() => Filesystem.MoveFile(oldPath, newPath, false));
    }

    [ScenarioStep(04)]
    public async Task Step04b_ShouldFailToMoveFileToDirectory()
    {
        var oldPath = Path.GetFullPath("example_b.txt", BasePath);
        var newPath = Path.GetFullPath("Sub", BasePath);
        Assert.True(await Filesystem.HasFileAt(oldPath));
        Assert.True(await Filesystem.HasDirectoryAt(newPath));

        await Assert.ThrowsAsync<IOException>(() => Filesystem.MoveFile(oldPath, newPath, true));
    }

    [ScenarioStep(04)]
    public async Task Step04c_ShouldFailToMoveNonExistentFile()
    {
        var oldPath = Path.GetFullPath("example_z.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_z.txt", BasePath);
        Assert.False(await Filesystem.HasFileAt(oldPath));
        Assert.False(await Filesystem.HasFileAt(newPath));

        await Assert.ThrowsAsync<FileNotFoundException>(() => Filesystem.MoveFile(oldPath, newPath, true));
    }

    [ScenarioStep(05)]
    public async Task Step05_ShouldMoveFileToOccupiedLocationWithOverwrite()
    {
        var oldPath = Path.GetFullPath("example_b.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_a.txt", BasePath);
        Assert.True(await Filesystem.HasFileAt(oldPath));
        Assert.True(await Filesystem.HasFileAt(newPath));

        await Filesystem.MoveFile(oldPath, newPath, true);
        Assert.False(await Filesystem.HasFileAt(oldPath));
        Assert.True(await Filesystem.HasFileAt(newPath));
        Assert.Equal("Lorem ipsum 32", await Filesystem.ReadFileText(newPath, Encoding.UTF32));
    }

    // ------------
    // Copying file
    // ------------

    [ScenarioStep(06)]
    public async Task Step06_ShouldCopyFileToEmptyLocationWithoutOverwrite()
    {
        var sourcePath = Path.GetFullPath("example_c.txt", BasePath);
        var destPath = Path.GetFullPath("Sub/example_c.txt", BasePath);
        Assert.True(await Filesystem.HasFileAt(sourcePath));
        Assert.False(await Filesystem.HasFileAt(destPath));

        await Filesystem.CopyFile(sourcePath, destPath, false);

        Assert.True(await Filesystem.HasFileAt(sourcePath));
        Assert.Equal(["Lorem", "Ipsum"], await Filesystem.ReadFileLines(sourcePath));
        Assert.True(await Filesystem.HasFileAt(destPath));
        Assert.Equal(["Lorem", "Ipsum"], await Filesystem.ReadFileLines(destPath));
    }

    [ScenarioStep(07)]
    public async Task Step07a_ShouldFailToCopyFileToOccupiedLocationWithoutOverwrite()
    {
        var sourcePath = Path.GetFullPath("example_d.txt", BasePath);
        var destPath = Path.GetFullPath("Sub/example_c.txt", BasePath);
        Assert.True(await Filesystem.HasFileAt(sourcePath));
        Assert.True(await Filesystem.HasFileAt(destPath));

        await Assert.ThrowsAsync<IOException>(() => Filesystem.CopyFile(sourcePath, destPath, false));
    }

    [ScenarioStep(07)]
    public async Task Step07b_ShouldFailToCopyFileToDirectory()
    {
        var sourcePath = Path.GetFullPath("example_d.txt", BasePath);
        var destPath = Path.GetFullPath("Sub", BasePath);
        Assert.True(await Filesystem.HasFileAt(sourcePath));
        Assert.True(await Filesystem.HasDirectoryAt(destPath));

        await Assert.ThrowsAsync<IOException>(() => Filesystem.CopyFile(sourcePath, destPath, false));
    }

    [ScenarioStep(07)]
    public async Task Step07c_ShouldFailToCopyNonExistentFile()
    {
        var oldPath = Path.GetFullPath("example_z.txt", BasePath);
        var newPath = Path.GetFullPath("Sub/example_z.txt", BasePath);
        Assert.False(await Filesystem.HasFileAt(oldPath));
        Assert.False(await Filesystem.HasFileAt(newPath));

        await Assert.ThrowsAsync<FileNotFoundException>(() => Filesystem.CopyFile(oldPath, newPath, true));
    }

    [ScenarioStep(08)]
    public async Task Step08_ShouldCopyFileToOccupiedLocationWithOverwrite()
    {
        var sourcePath = Path.GetFullPath("example_d.txt", BasePath);
        var destPath = Path.GetFullPath("Sub/example_c.txt", BasePath);
        Assert.True(await Filesystem.HasFileAt(sourcePath));
        Assert.True(await Filesystem.HasFileAt(destPath));

        await Filesystem.CopyFile(sourcePath, destPath, true);
        Assert.True(await Filesystem.HasFileAt(sourcePath));
        Assert.Equal(["Lorem", "Ipsum", "32"], await Filesystem.ReadFileLines(sourcePath, Encoding.UTF32));
        Assert.True(await Filesystem.HasFileAt(destPath));
        Assert.Equal(["Lorem", "Ipsum", "32"], await Filesystem.ReadFileLines(destPath, Encoding.UTF32));
    }

    // -------------
    // Deleting file
    // -------------

    [ScenarioStep(09)]
    public async Task Step09a_ShouldDeleteExistingFile()
    {
        var filePath = Path.GetFullPath("example_e.dat", BasePath);
        Assert.True(await Filesystem.HasFileAt(filePath));
        await Filesystem.DeleteFile(filePath);
        Assert.False(await Filesystem.HasFileAt(filePath));
    }

    [ScenarioStep(09)]
    public async Task Step09b_ShouldFailToDeleteDirectory()
    {
        var filePath = Path.GetFullPath("Sub", BasePath);
        Assert.True(await Filesystem.HasDirectoryAt(filePath));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Filesystem.DeleteFile(filePath));
    }
}
