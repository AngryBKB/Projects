using System.Collections;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine.Networking;

public static class Zip {
    static Zip() {
        ZipConstants.DefaultCodePage = System.Text.Encoding.UTF8.CodePage;
    }
    
    public static void CompressFile(string inputPath, string outputPath, int level = 6) {
        var outputStream = new ZipOutputStream(File.Create(outputPath));
        outputStream.SetLevel(level);
        DoCompressFile(inputPath, inputPath, outputStream);
        outputStream.Dispose();
    }

    private static void DoCompressFile(string filename, string entryname, ZipOutputStream outputStream) {
        byte[] bytes = File.ReadAllBytes(filename);
        ZipEntry entry = new ZipEntry(entryname) {Size = bytes.Length};
        outputStream.PutNextEntry(entry);
        outputStream.Write(bytes, 0, bytes.Length);
    }

    public static void CompressDirectory(string inputPath, string outputPath, int level = 6) {
        var outputStream = new ZipOutputStream(File.Create(outputPath));
        outputStream.SetLevel(level);
        DoCompressDirectory(inputPath, inputPath, outputStream);
        outputStream.Dispose();
    }

    private static void DoCompressDirectory(string inputPath, string basePath, ZipOutputStream outputStream) {
        string[] filenames = Directory.GetFileSystemEntries(inputPath);
        if (filenames.Length == 0) {
            var entry = new ZipEntry(inputPath + "\\");
            outputStream.PutNextEntry(entry);
        }
        else {
            foreach (var filename in filenames) {
                if (File.Exists(filename)) {
                    DoCompressFile(filename, filename.Replace(basePath + "\\", ""), outputStream);
                }
                else {
                    DoCompressDirectory(filename, basePath, outputStream);
                }
            }
        }
    }

    public static IEnumerator Decompress(string inputPath, string outputPath, Callback<long, long, bool> onLoading) {
        UnityWebRequest webRequest = new UnityWebRequest(inputPath) {downloadHandler = new DownloadHandlerBuffer()};
        yield return webRequest.SendWebRequest();

        MemoryStream stream = new MemoryStream(((DownloadHandlerBuffer)webRequest.downloadHandler).data);
        var inputStream = new ZipInputStream(stream);
        long unzipSize = 0;
        long totalSize = stream.Length;
        onLoading?.Invoke(unzipSize, totalSize, false);
        ZipEntry entry = inputStream.GetNextEntry();
        while (entry != null) {
            if (entry.IsDirectory) {
                string path = Path.Combine(outputPath, entry.Name);
                Directory.CreateDirectory(path);
            }
            else {
                string path = Path.Combine(outputPath, entry.Name);
#if UNITY_EDITOR
                path = path.Replace('\\', '/');
#endif
                Directory.CreateDirectory(path.Substring(0, path.LastIndexOf('/')));

                byte[] buffer = new byte[entry.Size];
                inputStream.Read(buffer, 0, buffer.Length);
                File.WriteAllBytes(path, buffer);
                
                unzipSize += entry.CompressedSize;
                onLoading?.Invoke(unzipSize, totalSize, false);
            }

            yield return null;
            entry = inputStream.GetNextEntry();
        }

        onLoading?.Invoke(totalSize, totalSize, true);
        inputStream.Dispose();
    }
}