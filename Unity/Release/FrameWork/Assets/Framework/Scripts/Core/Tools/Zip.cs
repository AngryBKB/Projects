// using System;
// using System.Collections;
// using System.Collections.Generic;
// using System.IO;
// using System.IO.Compression;
// using UnityEngine;
// using UnityEngine.Networking;
// using CompressionLevel = System.IO.Compression.CompressionLevel;
//
// namespace Framework.Core
// {
//     public class Zip
//     {
//
// #if UNITY_EDITOR
//         private static void CompressFile(string inputPath, string outputPath, CompressionLevel level = CompressionLevel.Optimal)
//         {
//             CompressFiles(new[] {inputPath}, outputPath, level);
//         }
//
//         public static void CompressFiles(IEnumerable<string> inputPaths, string outputPath,  CompressionLevel level = CompressionLevel.Optimal)
//         {
//             var zipArchive = ZipFile.Open(outputPath, ZipArchiveMode.Create);
//
//             foreach (var inputPath in inputPaths)
//             {
//                 DoCompressFile(inputPath, inputPath, zipArchive, level);
//             }
//         
//             zipArchive.Dispose();
//         }
//
//         private static void DoCompressFile(string file, string entryName, ZipArchive zipArchive, CompressionLevel level)
//         {
//             zipArchive.CreateEntryFromFile(file, entryName, level);
//         }
//
//         public static void CompressDirectory(string inputPath, string outputPath, CompressionLevel level = CompressionLevel.Optimal)
//         {
//             CompressDirectories(new[] {inputPath}, outputPath, level);
//         }
//     
//         public static void CompressDirectories(IEnumerable<string> inputPaths, string outputPath, CompressionLevel level = CompressionLevel.Optimal)
//         {
//             IOUtility.MakeSureParentDirectory(outputPath);
//             var zipArchive = ZipFile.Open(outputPath, ZipArchiveMode.Create);
//             foreach (var inputPath in inputPaths)
//             {
//                 DoCompressDirectory(inputPath, inputPath.Substring(0, inputPath.LastIndexOf('/') + 1), zipArchive, level);
//             }
//         
//             zipArchive.Dispose();
//         }
//
//         private static void DoCompressDirectory(string inputPath, string basePath, ZipArchive zipArchive, CompressionLevel level)
//         {
//             string[] files = Directory.GetFileSystemEntries(inputPath);
//             if (files.Length == 0)
//             {
//                 string path = inputPath.Replace(basePath, "") + "\\";
//                 zipArchive.CreateEntry(path, level);
//             }
//             else
//             {
//                 foreach (var file in files)
//                 {
//                     if (File.Exists(file))
//                     {
//                         DoCompressFile(file, file.Replace(basePath, ""), zipArchive, level);
//                     }
//                     else
//                     {
//                         DoCompressDirectory(file, basePath, zipArchive, level);
//                     }
//                 }
//             }
//         }
// #endif
//
//         public static IEnumerator Decompress(string inputPath, string outputPath, Callback<long, long, bool> onLoading = null)
//         {
//             var webRequest = UnityWebRequest.Get(inputPath);
//             yield return webRequest.SendWebRequest();
//
//             byte[] bytes = webRequest.downloadHandler.data;
//             webRequest.Dispose();
//         
//             yield return Decompress(bytes, outputPath, onLoading);
//         }
//
//         public static IEnumerator Decompress(byte[] bytes, string outputPath, Callback<long, long, bool> onLoading = null)
//         {
//             yield return Decompress(new MemoryStream(bytes), outputPath, onLoading);
//         }
//
//         public static IEnumerator Decompress(Stream stream, string outputPath, Callback<long, long, bool> onLoading = null)
//         {
//             ZipArchive zipArchive = new ZipArchive(stream);
//         
//             long unzipSize = 0;
//             long totalSize = stream.Length;
//         
//             onLoading?.Invoke(unzipSize, totalSize, false);
//             foreach (var entry in zipArchive.Entries)
//             {
//                 DateTime dateTime = DateTime.Now;
//             
//                 string path = Path.Combine(outputPath, entry.FullName).Replace('\\', '/');;
//                 IOUtility.MakeSureParentDirectory(path);
//             
//                 entry.ExtractToFile(path);
//             
//                 unzipSize += entry.CompressedLength;
//                 onLoading?.Invoke(unzipSize, totalSize, false);
//                 yield return new WaitForSeconds((DateTime.Now - dateTime).Milliseconds / 2000f);
//             }
//
//             onLoading?.Invoke(totalSize, totalSize, true);
//             zipArchive.Dispose();
//         }
//     }
// }