using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Alphicsh.Alcorlib.Services;

// excluding the async filesystem from the test coverage for now
// it may be enabled once it's tested as a part of a file manager utility
[ExcludeFromCodeCoverage]
public class RawFilesystemAsync : IRawFilesystemAsync
{
    // ------
    // Checks
    // ------

    public Task<bool> HasDirectoryAt(string path, CancellationToken ct = default)
        => Task.FromResult(Directory.Exists(path));

    public Task<bool> HasFileAt(string path, CancellationToken ct = default)
        => Task.FromResult(File.Exists(path));

    public Task<bool> HasItemAt(string path, CancellationToken ct = default)
        => Task.FromResult(Directory.Exists(path) || File.Exists(path));

    // ---------------
    // File management
    // ---------------

    public Task MoveFile(string oldPath, string newPath, bool overwrite, CancellationToken ct = default)
    {
        File.Move(oldPath, newPath, overwrite);
        return Task.CompletedTask;
    }

    public Task CopyFile(string sourcePath, string destPath, bool overwrite, CancellationToken ct = default)
    {
        File.Copy(sourcePath, destPath, overwrite);
        return Task.CompletedTask;
    }

    public Task DeleteFile(string path, CancellationToken ct = default)
    {
        File.Delete(path);
        return Task.CompletedTask;
    }

    // ---------------
    // Content reading
    // ---------------

    public Task<string> ReadFileText(string path, CancellationToken ct = default)
        => File.ReadAllTextAsync(path, ct);

    public Task<string> ReadFileText(string path, Encoding encoding, CancellationToken ct = default)
        => File.ReadAllTextAsync(path, encoding, ct);

    public Task<string[]> ReadFileLines(string path, CancellationToken ct = default)
        => File.ReadAllLinesAsync(path, ct);

    public Task<string[]> ReadFileLines(string path, Encoding encoding, CancellationToken ct = default)
        => File.ReadAllLinesAsync(path, encoding, ct);

    public Task<byte[]> ReadFileBytes(string path, CancellationToken ct = default)
        => File.ReadAllBytesAsync(path, ct);

    // ---------------
    // Content writing
    // ---------------

    public Task WriteFileText(string path, string content, CancellationToken ct = default)
        => File.WriteAllTextAsync(path, content, ct);

    public Task WriteFileText(string path, string content, Encoding encoding, CancellationToken ct = default)
        => File.WriteAllTextAsync(path, content, encoding, ct);

    public Task WriteFileLines(string path, string[] lines, CancellationToken ct = default)
        => File.WriteAllLinesAsync(path, lines, ct);

    public Task WriteFileLines(string path, string[] lines, Encoding encoding, CancellationToken ct = default)
        => File.WriteAllLinesAsync(path, lines, encoding, ct);

    public Task WriteFileBytes(string path, byte[] bytes, CancellationToken ct = default)
        => File.WriteAllBytesAsync(path, bytes, ct);
}
