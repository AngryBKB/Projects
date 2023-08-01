// using System.Collections;
// using System.Collections.Generic;
// using System.IO;
// using System.IO.Compression;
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
//             var files = Directory.GetFileSystemEntries(inputPath);
//             if (files.Length == 0)
//             {
//                 var path = inputPath.Replace(basePath, "") + "\\";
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
//         public static IEnumerator Decompress(string inputPath, string outputPath)
//         {
//             var webRequest = UnityWebRequest.Get(inputPath);
//             yield return webRequest.SendWebRequest();
//
//             var bytes = webRequest.downloadHandler.data;
//             webRequest.Dispose();
//         
//             yield return Decompress(bytes, outputPath);
//         }
//
//         public static IEnumerator Decompress(byte[] bytes, string outputPath)
//         {
//             yield return Decompress(new MemoryStream(bytes), outputPath);
//         }
//
//         public static IEnumerator Decompress(Stream stream, string outputPath)
//         {
//             var zipArchive = new ZipArchive(stream);
//         
//             long unzipSize = 0;
//             var totalSize = stream.Length;
//         
//             foreach (var entry in zipArchive.Entries)
//             {
//                 var path = IOUtility.Combine(outputPath, entry.FullName).Replace('\\', '/');;
//                 IOUtility.MakeSureParentDirectory(path);
//             
//                 entry.ExtractToFile(path);
//             
//                 unzipSize += entry.CompressedLength;
//
//                 yield return null;
//             }
//             
//             zipArchive.Dispose();
//         }
//     }
// }