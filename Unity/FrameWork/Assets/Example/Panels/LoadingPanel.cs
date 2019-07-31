using System.Collections;
using System.Collections.Generic;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

public class LoadingPanel : Panel {
    private XText text;

    protected override void OnInit() {
        text = transform.Find("Text").GetComponent<XText>();
        StartCoroutine(Zip.Decompress(@"F:\Projects\Unity\FrameWork\AssetBundles\AssetBundles.zip",
            Application.persistentDataPath + "/AssetBundle",
            (unzipSize, totalSize) => {
                float progress = (float) unzipSize / totalSize * 100;
                text.text = progress.ToString("00.00") + "%";

                if (unzipSize == totalSize) {
                    UIManager.Instance.CloseUI(UIType.Loading);
                    SceneManager.Instance.LoadScene(new TestScene());
                }
            }));
    }
}

public static class Zip {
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

    public static IEnumerator Decompress(string inputPath, string outputPath, Callback<long, long> onLoading) {
        var stream = File.OpenRead(inputPath);
        var inputStream = new ZipInputStream(stream);
        long unzipSize = 0;
        long totalSize = stream.Length;
        onLoading?.Invoke(unzipSize, totalSize);
        ZipEntry entry = inputStream.GetNextEntry();
        while (entry != null) {
            if (entry.IsDirectory) {
                string path = Path.Combine(outputPath, entry.Name);
                Directory.CreateDirectory(path);
            }
            else {
                string path = Path.Combine(outputPath, entry.Name);
                Directory.CreateDirectory(path.Substring(0, path.LastIndexOf('\\')));
                
                byte[] buffer = new byte[entry.Size];
                inputStream.Read(buffer, 0, buffer.Length);
                File.WriteAllBytes(path, buffer);

                unzipSize += entry.CompressedSize;
                onLoading?.Invoke(unzipSize, totalSize);
            }

            yield return null;
            entry = inputStream.GetNextEntry();
        }

        onLoading?.Invoke(totalSize, totalSize);
        inputStream.Dispose();
    }
}