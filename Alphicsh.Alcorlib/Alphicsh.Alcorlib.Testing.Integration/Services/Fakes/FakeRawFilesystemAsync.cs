using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Alphicsh.Alcorlib.Services;

namespace Alphicsh.Alcorlib.Testing.Services.Fakes;

public class FakeRawFilesystemAsync : IRawFilesystemAsync
{
    private FakeRawFilesystem SyncFilesystem { get; } = new FakeRawFilesystem();

    // ------
    // Checks
    // ------

    public Task<bool> HasDirectoryAt(string path, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.HasDirectoryAt(path));

    public Task<bool> HasFileAt(string path, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.HasFileAt(path));

    public Task<bool> HasItemAt(string path, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.HasItemAt(path));

    // ---------------
    // File management
    // ---------------

    public Task MoveFile(string oldPath, string newPath, bool overwrite, CancellationToken ct = default)
    {
        SyncFilesystem.MoveFile(oldPath, newPath, overwrite);
        return Task.CompletedTask;
    }

    public Task CopyFile(string sourcePath, string destPath, bool overwrite, CancellationToken ct = default)
    {
        SyncFilesystem.CopyFile(sourcePath, destPath, overwrite);
        return Task.CompletedTask;
    }

    public Task DeleteFile(string path, CancellationToken ct = default)
    {
        SyncFilesystem.DeleteFile(path);
        return Task.CompletedTask;
    }

    // ---------------
    // Content reading
    // ---------------

    public Task<string> ReadFileText(string path, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.ReadFileText(path));

    public Task<string> ReadFileText(string path, Encoding encoding, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.ReadFileText(path, encoding));

    public Task<string[]> ReadFileLines(string path, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.ReadFileLines(path));

    public Task<string[]> ReadFileLines(string path, Encoding encoding, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.ReadFileLines(path, encoding));

    public Task<byte[]> ReadFileBytes(string path, CancellationToken ct = default)
        => Task.FromResult(SyncFilesystem.ReadFileBytes(path));

    // ---------------
    // Content writing
    // ---------------

    public Task WriteFileText(string path, string content, CancellationToken ct = default)
    {
        SyncFilesystem.WriteFileText(path, content);
        return Task.CompletedTask;
    }

    public Task WriteFileText(string path, string content, Encoding encoding, CancellationToken ct = default)
    {
        SyncFilesystem.WriteFileText(path, content, encoding);
        return Task.CompletedTask;
    }

    public Task WriteFileLines(string path, string[] lines, CancellationToken ct = default)
    {
        SyncFilesystem.WriteFileLines(path, lines);
        return Task.CompletedTask;
    }

    public Task WriteFileLines(string path, string[] lines, Encoding encoding, CancellationToken ct = default)
    {
        SyncFilesystem.WriteFileLines(path, lines, encoding);
        return Task.CompletedTask;
    }

    public Task WriteFileBytes(string path, byte[] bytes, CancellationToken ct = default)
    {
        SyncFilesystem.WriteFileBytes(path, bytes);
        return Task.CompletedTask;
    }
}
