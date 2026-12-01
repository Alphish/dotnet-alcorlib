using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Alphicsh.Alcorlib.Services;

namespace Alphicsh.Alcorlib.Testing.Services.Fakes;

public class FakeRawFilesystem : IRawFilesystem
{
    private HashSet<string> Directories { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, byte[]> Files { get; } = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

    // ------
    // Checks
    // ------

    public bool HasDirectoryAt(string path)
        => Directories.Contains(Path.GetFullPath(path));

    public bool HasFileAt(string path)
        => Files.ContainsKey(Path.GetFullPath(path));

    public bool HasItemAt(string path)
        => HasDirectoryAt(path) || HasFileAt(path);

    // ---------------
    // File management
    // ---------------

    public void MoveFile(string oldPath, string newPath, bool overwrite)
    {
        CopyFile(oldPath, newPath, overwrite);
        DeleteFile(oldPath);
    }

    public void CopyFile(string sourcePath, string destPath, bool overwrite)
    {
        sourcePath = Path.GetFullPath(sourcePath);
        destPath = Path.GetFullPath(destPath);

        if (!HasFileAt(sourcePath))
            throw new FileNotFoundException();
        else if (HasDirectoryAt(destPath))
            throw new IOException();
        else if (!overwrite && HasFileAt(destPath))
            throw new IOException();

        SetFile(destPath, Files[sourcePath]);
    }

    public void DeleteFile(string path)
    {
        path = Path.GetFullPath(path);
        if (HasDirectoryAt(path))
            throw new UnauthorizedAccessException();

        Files.Remove(path);
    }

    // ---------------
    // Content reading
    // ---------------

    public string ReadFileText(string path)
    {
        var bytes = ReadFileBytes(path);
        return DetectEncoding(bytes).GetString(bytes);
    }

    public string ReadFileText(string path, Encoding encoding)
        => encoding.GetString(ReadFileBytes(path));

    public string[] ReadFileLines(string path)
        => SplitLines(ReadFileText(path));

    public string[] ReadFileLines(string path, Encoding encoding)
        => SplitLines(ReadFileText(path, encoding));

    public byte[] ReadFileBytes(string path)
    {
        return Files.TryGetValue(Path.GetFullPath(path), out var result)
            ? result
            : throw new FileNotFoundException();
    }

    // ---------------
    // Content writing
    // ---------------

    public void WriteFileText(string path, string content)
        => WriteFileText(path, content, Encoding.Default);

    public void WriteFileText(string path, string content, Encoding encoding)
        => WriteFileBytes(path, encoding.GetBytes(content));

    public void WriteFileLines(string path, string[] lines)
        => WriteFileText(path, string.Join(Environment.NewLine, lines));

    public void WriteFileLines(string path, string[] lines, Encoding encoding)
        => WriteFileText(path, string.Join(Environment.NewLine, lines), encoding);

    public void WriteFileBytes(string path, byte[] bytes)
    {
        path = Path.GetFullPath(path);
        if (Directories.Contains(path))
            throw new UnauthorizedAccessException();

        SetFile(path, bytes);
    }

    // -------
    // Helpers
    // -------

    private void SetFile(string path, byte[] bytes)
    {
        var directoryPath = Path.GetDirectoryName(path);
        while (!string.IsNullOrEmpty(directoryPath))
        {
            Directories.Add(directoryPath);
            directoryPath = Path.GetDirectoryName(directoryPath);
        }

        Files[path] = bytes;
    }

    private Encoding DetectEncoding(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var reader = new StreamReader(stream, true);
        return reader.CurrentEncoding;
    }

    private static string[] NewlineDelimiters { get; } = ["\r\n", "\n", "\r"];

    private string[] SplitLines(string str)
    {
        var result = str.Split(NewlineDelimiters, StringSplitOptions.None);
        if (result[^1] == "")
            return result.AsSpan().Slice(0, result.Length - 1).ToArray();
        else
            return result;
    }
}
