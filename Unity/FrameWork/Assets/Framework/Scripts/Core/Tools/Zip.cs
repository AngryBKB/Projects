using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;
using UnityEngine.Networking;

public class Zip {
    static Zip() {
        ZipConstants.DefaultCodePage = System.Text.Encoding.UTF8.CodePage;
    }
    
#if UNITY_EDITOR
    public static void CompressFile(string inputPath, string outputPath,  int level = 6, string password = null) {
        CompressFiles(new[] {inputPath}, outputPath, level, password);
    }

    public static void CompressFiles(IEnumerable<string> inputPaths, string outputPath, int level = 6, string password = null) {
        var outputStream = new ZipOutputStream(File.Create(outputPath)) {Password = password};
        outputStream.SetLevel(level);
        foreach (var inputPath in inputPaths) {
            DoCompressFile(inputPath, inputPath, outputStream);
        }
        outputStream.Dispose();
    }

    private static void DoCompressFile(string filename, string entryName, ZipOutputStream outputStream) {
        byte[] bytes = File.ReadAllBytes(filename);
        ZipEntry entry = new ZipEntry(entryName) {Size = bytes.Length};
        outputStream.PutNextEntry(entry);
        outputStream.Write(bytes, 0, bytes.Length);
    }

    public static void CompressDirectory(string inputPath, string outputPath, int level = 6, string pattern = @"[\s\S]*", string password = null) {
        CompressDirectories(new[] {inputPath}, outputPath, level, pattern, password);
    }

    public static void CompressDirectories(IEnumerable<string> inputPaths, string outputPath, int level = 6, string pattern = @"[\s\S]*", string password = null) {
        var outputStream = new ZipOutputStream(File.Create(outputPath)) {Password = password};
        outputStream.SetLevel(level);
        Regex regex = new Regex(pattern);
        foreach (var inputPath in inputPaths) {
            DoCompressDirectory(inputPath, inputPath.Substring(0, inputPath.LastIndexOf('/')), outputStream, regex);
        }
        outputStream.Dispose();
    }

    private static void DoCompressDirectory(string inputPath, string basePath, ZipOutputStream outputStream, Regex regex) {
        if (!regex.IsMatch(inputPath)) {
            return;
        }
        
        string[] filenames = Directory.GetFileSystemEntries(inputPath);
        if (filenames.Length == 0) {
            var entry = new ZipEntry(inputPath + "\\"); 
            outputStream.PutNextEntry(entry);
        }
        else {
            foreach (var filename in filenames) {
                if (!regex.IsMatch(filename)) {
                    continue;
                }
                
                if (File.Exists(filename)) {
                    DoCompressFile(filename, filename.Replace(basePath + "/", ""), outputStream);
                }
                else {
                    DoCompressDirectory(filename, basePath, outputStream, regex);
                }
            }
        }
    }
#endif

    public static IEnumerator Decompress(string inputPath, string outputPath, Callback<long, long, bool> onLoading = null, string password = null) {
        var webRequest = UnityWebRequest.Get(inputPath);
        yield return webRequest.SendWebRequest();

        byte[] bytes = webRequest.downloadHandler.data;
        webRequest.Dispose();
        
        yield return Decompress(bytes, outputPath, onLoading, password);
    }

    public static IEnumerator Decompress(byte[] bytes, string outputPath, Callback<long, long, bool> onLoading = null,
        string password = null) {
        yield return Decompress(new MemoryStream(bytes), outputPath, onLoading, password);
    }

    public static IEnumerator Decompress(Stream stream, string outputPath, Callback<long, long, bool> onLoading = null, string password = null) {
        var inputStream = new ZipInputStream(stream) {Password = password};
        
        long unzipSize = 0;
        long totalSize = stream.Length;
        onLoading?.Invoke(unzipSize, totalSize, false);
        
        ZipEntry entry = inputStream.GetNextEntry();
        while (entry != null) {
            DateTime dateTime = DateTime.Now;
            if (entry.IsDirectory) {
                string path = Path.Combine(outputPath, entry.Name).Replace('\\', '/');
                Directory.CreateDirectory(path);
            }
            else {
                byte[] buffer = new byte[entry.Size];
                inputStream.Read(buffer, 0, buffer.Length);
                
                string path = Path.Combine(outputPath, entry.Name).Replace('\\', '/');
                Directory.CreateDirectory(path.Substring(0, path.LastIndexOf('/')));
                File.WriteAllBytes(path, buffer);
                
                unzipSize += entry.CompressedSize;
                onLoading?.Invoke(unzipSize, totalSize, false);
            }

            yield return new WaitForSeconds((DateTime.Now - dateTime).Milliseconds / 2000f);
            entry = inputStream.GetNextEntry();
        }

        onLoading?.Invoke(totalSize, totalSize, true);
        inputStream.Dispose();

        yield return null;
    }
}