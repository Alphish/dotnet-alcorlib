using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Alphicsh.Alcorlib.Services;

public interface IRawFilesystemAsync
{
    // Checks

    Task<bool> HasDirectoryAt(string path, CancellationToken ct = default);
    Task<bool> HasFileAt(string path, CancellationToken ct = default);
    Task<bool> HasItemAt(string path, CancellationToken ct = default);

    // File management

    Task MoveFile(string oldPath, string newPath, bool overwrite, CancellationToken ct = default);
    Task CopyFile(string sourcePath, string destPath, bool overwrite, CancellationToken ct = default);
    Task DeleteFile(string path, CancellationToken ct = default);

    // Reading

    Task<string> ReadFileText(string path, CancellationToken ct = default);
    Task<string> ReadFileText(string path, Encoding encoding, CancellationToken ct = default);
    Task<string[]> ReadFileLines(string path, CancellationToken ct = default);
    Task<string[]> ReadFileLines(string path, Encoding encoding, CancellationToken ct = default);
    Task<byte[]> ReadFileBytes(string path, CancellationToken ct = default);

    // Writing

    Task WriteFileText(string path, string content, CancellationToken ct = default);
    Task WriteFileText(string path, string content, Encoding encoding, CancellationToken ct = default);
    Task WriteFileLines(string path, string[] lines, CancellationToken ct = default);
    Task WriteFileLines(string path, string[] lines, Encoding encoding, CancellationToken ct = default);
    Task WriteFileBytes(string path, byte[] bytes, CancellationToken ct = default);
}
