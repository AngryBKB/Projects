using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Framework.Core
{
    public static partial class IOUtility
    {
        public static void TryDelete(string path)
        {
            // try
            // {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                else if (Directory.Exists(path))
                {
                    Directory.Delete(path, true);
                }
            // }
            // catch
            // {
            //     // ...
            // }
        }

        public static void ClearDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                return;
            }

            var entries = Directory.GetFileSystemEntries(path);
            foreach (var entry in entries)
            {
                TryDelete(entry);
            }
        }

        public static void DeleteFile(string path, bool deleteParentDirectoryIfEmpty = false)
        {
            File.Delete(path);
            if (deleteParentDirectoryIfEmpty)
            {
                var directory = Path.GetDirectoryName(path);
                DeleteDirectoryIfEmpty(directory);
            }
        }

        public static void DeleteDirectory(string path)
        {
            Directory.Delete(path);
        }

        public static byte[] ReadAllBytes(string path)
        {
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }

        public static bool TryReadAllBytes(string path, out byte[] bytes)
        {
            if (File.Exists(path))
            {
                bytes = File.ReadAllBytes(path);
                return true;
            }

            bytes = null;
            return false;
        }

        public static void WriteAllBytes(string path, BinaryBuffer buffer)
        {
            WriteAllBytes(path, buffer.GetBuffer(), buffer.GetCount());
        }

        public static void WriteAllBytes(string path, byte[] bytes)
        {
            WriteAllBytes(path, bytes, bytes.Length);
        }

        public static void WriteAllBytes(string path, byte[] bytes, int count)
        {
            MakeSureParentDirectory(path);

            var stream = File.Create(path);
            stream.Write(bytes, 0, count);
            stream.Close();
        }

        public static void WriteAllText(string path, string contents)
        {
            MakeSureParentDirectory(path);
            File.WriteAllText(path, contents);
        }

        public static string ReadAllText(string path)
        {
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }

        public static void CopyFile(string sourceName, string destName)
        {
            if (!File.Exists(sourceName))
            {
                return;
            }

            TryDelete(destName);
            MakeSureParentDirectory(destName);
            File.Copy(sourceName, destName);
        }

        public static void MakeSureParentDirectory(string path)
        {
            var directoryName = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directoryName))
            {
                Directory.CreateDirectory(directoryName);
            }
        }

        public static FileStream FileStream(string path, FileMode mode, FileAccess access)
        {
            MakeSureParentDirectory(path);
            return new FileStream(path, mode, access);
        }

        public static string[] GetFiles(string path, string searchPattern = "*", SearchOption searchOption = SearchOption.AllDirectories, Func<string, bool> predicate = null, Func<string, string> selector = null)
        {
            IEnumerable<string> results = Directory.GetFiles(path, searchPattern, searchOption);
            if (predicate != null)
            {
                results = results.Where(predicate);
            }

            if (selector != null)
            {
                results = results.Select(selector);
            }

            return results.ToArray();
        }

        public static void DeleteDirectoryIfEmpty(string path)
        {
            if (Directory.Exists(path) && Directory.GetFileSystemEntries(path).Length == 0)
            {
                Directory.Delete(path);
            }
        }

        public static string Combine(string path1, string path2)
        {
            return $"{path1}/{path2}";
        }
    }

#if UNITY_EDITOR
    public static partial class IOUtility
    {
        public static void RemoveUnusedFiles(string path, string[] usedFiles)
        {
            if (!Directory.Exists(path))
            {
                return;
            }
            
            var entries = GetFileSystemEntries(path, searchOption: SearchOption.AllDirectories).OrderByDescending(item => item.Length).ToArray();
            foreach (var entry in entries)
            {
                if (File.Exists(entry))
                {
                    var fileName = entry.Substring(path.Length + 1);
                    if (fileName.IsMetaFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.MetaExt.Length);
                        var filePath = $"{fileName}{Path.AltDirectorySeparatorChar}";
                        if (Array.Exists(usedFiles, name => name.StartsWith(filePath)))
                        {
                            continue;
                        }
                    }

                    if (fileName.IsManifestFile())
                    {
                        fileName = fileName.Remove(fileName.Length - PathUtility.ManifestExt.Length);
                    }

                    if (Array.Exists(usedFiles, name => name == fileName))
                    {
                        continue;
                    }

                    File.Delete(entry);
                    Debug.LogWarning($"remove unused file({entry})");
                }
                else
                {
                    DeleteDirectoryIfEmpty(entry);
                }
            }
        }
        
        public static void CopyDirectory(string from, string to, Func<string, bool> valid = null)
        {
            if (!Directory.Exists(from))
            {
                return;
            }

            Directory.CreateDirectory(to);
            var entries = GetFileSystemEntries(from);
            foreach (var entry in entries)
            {
                if (valid != null && !valid(entry))
                {
                    continue;
                }

                if (File.Exists(entry))
                {
                    var filename = Path.GetFileName(entry);
                    if (!string.IsNullOrEmpty(filename))
                    {
                        CopyFile(entry, Combine(to, filename));
                    }
                }
                else
                {
                    var directoryName = entry.Substring(entry.LastIndexOf(Path.AltDirectorySeparatorChar) + 1);
                    if (!string.IsNullOrEmpty(directoryName))
                    {
                        CopyDirectory(entry, Combine(to, directoryName), valid);
                    }
                }
            }
        }

        public static void MoveFile(string sourceName, string destName)
        {
            if (!File.Exists(sourceName))
            {
                return;
            }

            TryDelete(destName);
            MakeSureParentDirectory(destName);
            File.Move(sourceName, destName);
        }

        public static string[] GetFileSystemEntries(string path, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            var entries = Directory.GetFileSystemEntries(path, searchPattern, searchOption);
            return entries.Select(entry => entry.AltDirStyle()).ToArray();
        }

        public static string[] GetDirectories(string path, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly, Func<string, bool> predicate = null, Func<string, string> selector = null)
        {
            IEnumerable<string> results = Directory.GetDirectories(path, searchPattern, searchOption);
            if (predicate != null)
            {
                results = results.Where(predicate);
            }

            if (selector != null)
            {
                results = results.Select(selector);
            }

            return results.ToArray();
        }
    }
#endif
}