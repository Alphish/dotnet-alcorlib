using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Alphicsh.Alcorlib.Services;

// excluding the filesystem from the test coverage for now
// it may be enabled once it's tested as a part of a file manager utility
[ExcludeFromCodeCoverage]
public class RawFilesystem : IRawFilesystem
{
    // ------
    // Checks
    // ------

    public bool HasDirectoryAt(string path)
        => Directory.Exists(path);

    public bool HasFileAt(string path)
        => File.Exists(path);

    public bool HasItemAt(string path)
        => Directory.Exists(path) || File.Exists(path);

    // ---------------
    // File management
    // ---------------

    public void MoveFile(string oldPath, string newPath, bool overwrite)
        => File.Move(oldPath, newPath, overwrite);

    public void CopyFile(string sourcePath, string destPath, bool overwrite)
        => File.Copy(sourcePath, destPath, overwrite);

    public void DeleteFile(string path)
        => File.Delete(path);

    // ---------------
    // Content reading
    // ---------------

    public string ReadFileText(string path)
        => File.ReadAllText(path);

    public string ReadFileText(string path, Encoding encoding)
        => File.ReadAllText(path, encoding);

    public string[] ReadFileLines(string path)
        => File.ReadAllLines(path);

    public string[] ReadFileLines(string path, Encoding encoding)
        => File.ReadAllLines(path, encoding);

    public byte[] ReadFileBytes(string path)
        => File.ReadAllBytes(path);

    // ---------------
    // Content writing
    // ---------------

    public void WriteFileText(string path, string content)
        => File.WriteAllText(path, content);

    public void WriteFileText(string path, string content, Encoding encoding)
        => File.WriteAllText(path, content, encoding);

    public void WriteFileLines(string path, string[] lines)
        => File.WriteAllLines(path, lines);

    public void WriteFileLines(string path, string[] lines, Encoding encoding)
        => File.WriteAllLines(path, lines, encoding);

    public void WriteFileBytes(string path, byte[] bytes)
        => File.WriteAllBytes(path, bytes);
}
