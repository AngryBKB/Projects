using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using CompressionLevel = System.IO.Compression.CompressionLevel;

public class Zip {

#if UNITY_EDITOR
    public static void CompressFile(string inputPath, string outputPath,  int level = 6, string password = null) {
        CompressFiles(new[] {inputPath}, outputPath, level, password);
    }

    public static void CompressFiles(IEnumerable<string> inputPaths, string outputPath, int level = 6, string password = null) {
        var zipArchive = ZipFile.Open(outputPath, ZipArchiveMode.Create);

        foreach (var inputPath in inputPaths) {
            DoCompressFile(inputPath, inputPath, zipArchive);
        }
        zipArchive.Dispose();
    }

    private static void DoCompressFile(string file, string entryName, ZipArchive zipArchive) {
        zipArchive.CreateEntryFromFile(file, entryName, CompressionLevel.Optimal);
    }

    public static void CompressDirectory(string inputPath, string outputPath, int level = 6, string pattern = @"[\s\S]*", string password = null) {
        CompressDirectories(new[] {inputPath}, outputPath, level, pattern, password);
    }

    public static void CompressDirectories(IEnumerable<string> inputPaths, string outputPath, int level = 6, string pattern = @"[\s\S]*", string password = null) {
        var zipArchive = ZipFile.Open(outputPath, ZipArchiveMode.Create);
        Regex regex = new Regex(pattern);
        foreach (var inputPath in inputPaths) {
            DoCompressDirectory(inputPath, inputPath.Substring(0, inputPath.LastIndexOf('/')), zipArchive, regex);
        }
        
        zipArchive.Dispose();
    }

    private static void DoCompressDirectory(string inputPath, string basePath, ZipArchive zipArchive, Regex regex) {
        if (!regex.IsMatch(inputPath)) {
            return;
        }

        string[] files = Directory.GetFileSystemEntries(inputPath);
        if (files.Length == 0) {
            string path = inputPath.Replace(basePath + "/", "") + "\\";
            zipArchive.CreateEntry(path, CompressionLevel.Optimal);
        }
        else {
            foreach (var file in files) {
                if (!regex.IsMatch(file)) {
                    continue;
                }
                
                if (File.Exists(file)) {
                    DoCompressFile(file, file.Replace(basePath + "/", ""), zipArchive);
                }
                else {
                    DoCompressDirectory(file, basePath, zipArchive, regex);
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

    public static IEnumerator Decompress(byte[] bytes, string outputPath, Callback<long, long, bool> onLoading = null, string password = null) {
        yield return Decompress(new MemoryStream(bytes), outputPath, onLoading, password);
    }

    public static IEnumerator Decompress(Stream stream, string outputPath, Callback<long, long, bool> onLoading = null, string password = null) {
        ZipArchive zipArchive = new ZipArchive(stream);
        
        long unzipSize = 0;
        long totalSize = stream.Length;
        
        onLoading?.Invoke(unzipSize, totalSize, false);
        foreach (var entry in zipArchive.Entries) {
            DateTime dateTime = DateTime.Now;
            
            string path = Path.Combine(outputPath, entry.FullName).Replace('\\', '/');;
            string dir = path.Substring(0, path.LastIndexOf('/'));
            Directory.CreateDirectory(dir);
            entry.ExtractToFile(path);
            
            unzipSize += entry.CompressedLength;
            onLoading?.Invoke(unzipSize, totalSize, false);
            yield return new WaitForSeconds((DateTime.Now - dateTime).Milliseconds / 2000f);
        }

        onLoading?.Invoke(totalSize, totalSize, true);
        zipArchive.Dispose();
        yield return null;
    }
}