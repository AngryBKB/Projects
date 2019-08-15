using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

public static class IOHelper {
#if UNITY_EDITOR
    public static void CopyDirectory(string from, string to, string pattern = @"[\s\S]*") {
        CopyDirectory(from.Replace('\\', '/'), to.Replace('\\', '/'), new Regex(pattern));
    }

    public static void CopyDirectory(string from, string to, Regex regex) {
        if (!Directory.Exists(from)) {
            return;
        }

        Directory.CreateDirectory(to);
        string[] entries = Directory.GetFileSystemEntries(from).Select(str => str.Replace('\\', '/')).ToArray();
        foreach (var entry in entries) {
            if (!regex.IsMatch(entry)) {
                continue;
            }

            if (File.Exists(entry)) {
                string filename = Path.GetFileName(entry);
                if (!string.IsNullOrEmpty(filename)) {
                    CopyFile(entry, Path.Combine(to, filename));
                }
            }
            else {
                string directoryName = entry.Substring(entry.LastIndexOf('/') + 1);
                if (!string.IsNullOrEmpty(directoryName)) {
                    CopyDirectory(entry, Path.Combine(to, directoryName), regex);
                }
            }
        }
    }

    public static void DeleteDirectory(string path, bool recursive = false) {
        if (Directory.Exists(path)) {
            Directory.Delete(path, recursive);
        }
    }

    public static void DeleteDirectoryIfEmpty(string path) {
        if (Directory.Exists(path) && Directory.GetFileSystemEntries(path).Length == 0) {
            Directory.Delete(path);
        }
    }

    public static void DeleteFile(string path) {
        if (File.Exists(path)) {
            File.Delete(path);
        }
    }

    public static void MoveFile(string sourceFileName, string destFileName) {
        MakeSureParentDirectory(destFileName);
        DeleteFile(destFileName);
        File.Move(sourceFileName, destFileName);
    }

    public static void CopyFile(string sourceFileName, string destFileName) {
        MakeSureParentDirectory(destFileName);
        DeleteFile(destFileName);
        File.Copy(sourceFileName, destFileName);
    }
#endif

    public static void WriteAllBytes(string path, byte[] bytes) {
        WriteAllBytes(path, bytes, bytes.Length);
    }

    public static void WriteAllBytes(string path, byte[] bytes, int count) {
        MakeSureParentDirectory(path);

        FileStream stream = File.Create(path);
        stream.Write(bytes, 0, count);
        stream.Close();
    }
    
    public static void MakeSureParentDirectory(string path) {
        path = path.Replace('\\', '/');
        string dir = path.Substring(0, path.LastIndexOf('/'));
        Directory.CreateDirectory(dir);
    }
}