using System.Text;

namespace Alphicsh.Alcorlib.Services;

public interface IRawFilesystem
{
    // Checks

    bool HasDirectoryAt(string path);
    bool HasFileAt(string path);
    bool HasItemAt(string path);

    // File management

    void MoveFile(string oldPath, string newPath, bool overwrite);
    void CopyFile(string sourcePath, string destPath, bool overwrite);
    void DeleteFile(string path);

    // Content reading

    string ReadFileText(string path);
    string ReadFileText(string path, Encoding encoding);
    string[] ReadFileLines(string path);
    string[] ReadFileLines(string path, Encoding encoding);
    byte[] ReadFileBytes(string path);

    // Content writing

    void WriteFileText(string path, string content);
    void WriteFileText(string path, string content, Encoding encoding);
    void WriteFileLines(string path, string[] lines);
    void WriteFileLines(string path, string[] lines, Encoding encoding);
    void WriteFileBytes(string path, byte[] bytes);
}
