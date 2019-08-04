using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class FileManager : Manager<FileManager> {
    public bool isSaving { get; private set; }
    public bool isLoading { get; private set; }
    public string fileRootPath { get; private set; }

    private MemoryStream writeStream;
    private BinaryFormatter writeFormatter;
    private BinaryFormatter readFormatter;
    private readonly Queue<FileSaveInfo> waitingSaveFiles = new Queue<FileSaveInfo>();
    private readonly Queue<FileLoadInfo> waitingLoadFiles = new Queue<FileLoadInfo>();
    private readonly Queue<FileSaveInfo> savedFiles = new Queue<FileSaveInfo>();
    private readonly Queue<FileLoadInfo> loadedFiles = new Queue<FileLoadInfo>();

    private FileManager() {
        
    }

    private Coroutine coroutine;
    public override void Init() {
        fileRootPath = PathHelper.FileRootPath;
        Directory.CreateDirectory(fileRootPath);
        writeStream = new MemoryStream();
        writeFormatter = new BinaryFormatter();
        readFormatter = new BinaryFormatter();
        
        isSaving = false;
        isLoading = false;

        coroutine = GameManager.Instance.AddCoroutine(Update());
    }

    private IEnumerator Update() {
        while (true) {
            while (savedFiles.Count > 0) {
                var saveInfo = savedFiles.Dequeue();
                saveInfo.onSaved?.Invoke(saveInfo.result);
                PoolManager.Instance.ReleaseClass(saveInfo);
            }
            
            while (loadedFiles.Count > 0) {
                var loadInfo = loadedFiles.Dequeue();
                loadInfo.onLoaded(loadInfo.result);
                PoolManager.Instance.ReleaseClass(loadInfo);
            }
            
            yield return null;
        }
    }

    public void Save(string filename, Dictionary<string, string> value, Callback<bool> onSaved = null) {
        if (string.IsNullOrEmpty(filename) || value == null) {
            throw new ArgumentNullException();
        }
        
        var saveInfo = PoolManager.Instance.GetClass<FileSaveInfo>(filename, value, onSaved);
        waitingSaveFiles.Enqueue(saveInfo);
        
        DoSave();
    }

    private void DoSave() {
        if (isSaving || waitingSaveFiles.Count == 0) {
            return;
        }

        isSaving = true;
        var saveInfo = waitingSaveFiles.Dequeue();
        try {
            string savePath = Path.Combine(fileRootPath, saveInfo.filename);
            string parentDir = savePath.Substring(0, savePath.LastIndexOf('/'));
            Directory.CreateDirectory(parentDir);
            
            int length = Serialize(saveInfo.value, out var bytes);
            saveInfo.stream = File.Create(savePath);
            saveInfo.stream.BeginWrite(bytes, 0, length, OnSaveComplete, saveInfo);
            
        }
        catch (Exception e) {
            Log.Error($"[File Manager:DoSave] save file({saveInfo.filename}) failed! Exception: " + e.Message);

            saveInfo.result = false;
            savedFiles.Enqueue(saveInfo);

            isSaving = false;
            DoSave();
        }
    }

    private void OnSaveComplete(IAsyncResult ar) {
        var saveInfo = (FileSaveInfo) ar.AsyncState;
        saveInfo.stream.Close();
        saveInfo.result = true;
        savedFiles.Enqueue(saveInfo);
        
        isSaving = false;
        DoSave();
    }

    public void Load(string filename, Callback<Dictionary<string, string>> onLoaded) {
        if (string.IsNullOrEmpty(filename) || onLoaded == null) {
            throw new ArgumentNullException();
        }

        var loadInfo = PoolManager.Instance.GetClass<FileLoadInfo>(filename, onLoaded);
        waitingLoadFiles.Enqueue(loadInfo);
        DoLoad();
    }

    private void DoLoad() {
        if (isLoading || waitingLoadFiles.Count == 0) {
            return;
        }

        isLoading = true;
        var loadInfo = waitingLoadFiles.Dequeue();
        try {
            string loadPath = Path.Combine(fileRootPath, loadInfo.filename);
            loadInfo.stream = File.Open(loadPath, FileMode.Open);
            loadInfo.stream.BeginRead(loadInfo.bytes, 0, loadInfo.bytes.Length, OnLoadComplete, loadInfo);
        }
        catch (Exception e) {
            Log.Error($"[File Manager:DoLoad] load file({loadInfo.filename}) failed! Exception: " + e.Message);

            loadedFiles.Enqueue(loadInfo);
            
            isLoading = false;
            DoLoad();
        }
    }

    private void OnLoadComplete(IAsyncResult ar) {
        var loadInfo = (FileLoadInfo) ar.AsyncState;
        int length = loadInfo.stream.EndRead(ar);
        if (length > 0) {
            byte[] bytes = new byte[length];
            Array.Copy(loadInfo.bytes, 0, bytes, 0, length);
            loadInfo.buffer.AddRange(bytes);

            loadInfo.stream.BeginRead(loadInfo.bytes, 0, loadInfo.bytes.Length, OnLoadComplete, loadInfo);
        }
        else {
            loadInfo.result = (Dictionary<string, string>)Deserialize(loadInfo.buffer.ToArray());
            loadInfo.stream.Close();
            loadedFiles.Enqueue(loadInfo);
            
            isLoading = false;
            DoLoad();
        }
    }

    private int Serialize(object value, out byte[] bytes) {
        writeStream.SetLength(0);
        writeFormatter.Serialize(writeStream, value);
        bytes = writeStream.GetBuffer();
        return (int)writeStream.Length;
    }

    private object Deserialize(byte[] bytes) {
        MemoryStream memoryStream = new MemoryStream(bytes);
        var result = readFormatter.Deserialize(memoryStream);
        memoryStream.Close();
        return result;
    }

    public override void Dispose() {
        GameManager.Instance.RemoveCoroutine(coroutine);
        
        isSaving = true;
        isLoading = true;
        writeStream.Close();
        waitingSaveFiles.Clear();
        waitingLoadFiles.Clear();
        savedFiles.Clear();
        loadedFiles.Clear();

        writeStream = null;
        writeFormatter = null;
        readFormatter = null;
        coroutine = null;
        
        base.Dispose();
    }

    private class FileSaveInfo : ReusableClass {
        public string filename { get; private set; }
        
        public object value { get; private set; }

        public FileStream stream { get; set; }
        
        public Callback<bool> onSaved { get; private set; }
        
        public bool result { get; set; }

        private FileSaveInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            filename = (string) args[0];
            value = args[1];
            onSaved = (Callback<bool>) args[2];
        }

        protected override void OnUnspawn() {
            filename = "";
            value = null;
            stream = null;
            onSaved = null;
        }
    }

    private class FileLoadInfo : ReusableClass {
        public string filename { get; private set; }
        
        public FileStream stream { get; set; }
        
        public readonly byte[] bytes = new byte[1024];

        public readonly List<byte> buffer = new List<byte>();
        
        public Dictionary<string, string> result { get; set; }

        public Callback<Dictionary<string, string>> onLoaded { get; private set; }

        private FileLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            filename = (string) args[0];
            onLoaded = (Callback<Dictionary<string, string>>) args[1];
        }

        protected override void OnUnspawn() {
            filename = "";
            buffer.Clear();
            onLoaded = null;
            result = null;
            stream = null;
        }
    }
}