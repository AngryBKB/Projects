using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FileManager : Manager<FileManager> {
    public bool isSaving { get; private set; }
    public bool isLoading { get; private set; }
    public string fileRootPath { get; private set; }

    private BinaryBuffer writeBuffer;
    private BinaryBuffer readBuffer;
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
        writeBuffer = new BinaryBuffer();
        readBuffer = new BinaryBuffer();
        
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

        if (value.Count == 0) {
            Log.Warning("[File Manager:Save] the value is empty and will not save to file!");
            return;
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
            loadInfo.result = Deserialize(loadInfo.buffer.ToArray());
            loadInfo.stream.Close();
            loadedFiles.Enqueue(loadInfo);
            
            isLoading = false;
            DoLoad();
        }
    }

    private int Serialize(Dictionary<string, string> value, out byte[] bytes) {
        writeBuffer.Reset();
        int count = value.Count;
        writeBuffer.Write(count);
        foreach (var kv in value) {
            writeBuffer.Write(kv.Key);
            writeBuffer.Write(kv.Value);
        }

        bytes = writeBuffer.buffer;
        return writeBuffer.count;
    }

    private Dictionary<string, string> Deserialize(byte[] bytes) {
        Dictionary<string, string> result = new Dictionary<string, string>();
        readBuffer.Reset(bytes);
        int count = readBuffer.ReadInt();
        for (int i = 0; i < count; i++) {
            string key = readBuffer.ReadString();
            string value = readBuffer.ReadString();
            result[key] = value;
        }
        return result;
    }

    public override void Dispose() {
        GameManager.Instance.RemoveCoroutine(coroutine);
        
        isSaving = true;
        isLoading = true;
        waitingSaveFiles.Clear();
        waitingLoadFiles.Clear();
        savedFiles.Clear();
        loadedFiles.Clear();

        writeBuffer = null;
        readBuffer = null;
        coroutine = null;
        
        base.Dispose();
    }

    private class FileSaveInfo : ReusableClass {
        public string filename { get; private set; }
        
        public Dictionary<string, string> value { get; private set; }

        public FileStream stream { get; set; }
        
        public Callback<bool> onSaved { get; private set; }
        
        public bool result { get; set; }

        private FileSaveInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            filename = (string) args[0];
            value = (Dictionary<string, string>) args[1];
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