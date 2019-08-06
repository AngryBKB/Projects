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
    
    private MemoryStream serializeStrem;
    private BinaryFormatter serializer;
    private BinaryFormatter deserializer;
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

        serializeStrem = new MemoryStream();
        serializer = new BinaryFormatter();
        deserializer = new BinaryFormatter();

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

    public bool Save(string filename, object value) {
        if (string.IsNullOrEmpty(filename) || value == null) {
            throw new ArgumentNullException();
        }
        
        try {
            string savePath = Path.Combine(fileRootPath, filename);
            string parentDir = savePath.Substring(0, savePath.LastIndexOf('/'));
            Directory.CreateDirectory(parentDir);
        
            int length = Serialize(value, out var bytes);
            FileStream stream = File.Create(savePath, length);
            stream.Write(bytes, 0, length);
            stream.Close();
            return true;
        }
        catch (Exception e) {
            Log.Error($"[File Manager:Save] save file({filename}) failed! Exception: " + e.Message);
            return false;
        }
    }

    public void SaveAsync(string filename, object value, Callback<bool> onSaved = null) {
        if (string.IsNullOrEmpty(filename) || value == null) {
            throw new ArgumentNullException();
        }

        var saveInfo = PoolManager.Instance.GetClass<FileSaveInfo>(filename, value, onSaved);
        waitingSaveFiles.Enqueue(saveInfo);
        
        DoSaveAsync();
    }

    private void DoSaveAsync() {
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
            saveInfo.stream = File.Create(savePath, length);
            saveInfo.stream.BeginWrite(bytes, 0, length, OnSaveComplete, saveInfo);
        }
        catch (Exception e) {
            Log.Error($"[File Manager:DoSaveAsync] save file({saveInfo.filename}) failed! Exception: " + e.Message);

            saveInfo.result = false;
            savedFiles.Enqueue(saveInfo);

            isSaving = false;
            DoSaveAsync();
        }
    }

    private void OnSaveComplete(IAsyncResult ar) {
        var saveInfo = (FileSaveInfo) ar.AsyncState;
        saveInfo.stream.Close();
        saveInfo.result = true;
        savedFiles.Enqueue(saveInfo);
        
        isSaving = false;
        DoSaveAsync();
    }

    public object Load(string filename) {
        if (string.IsNullOrEmpty(filename)) {
            throw new ArgumentNullException();
        }

        try {
            string loadPath = Path.Combine(fileRootPath, filename);
            byte[] bytes = File.ReadAllBytes(loadPath);
            return Deserialize(bytes);
        }
        catch (Exception e) {
            Log.Error($"[File Manager:Load] load file({filename}) failed! Exception: " + e.Message);
            return null;
        }
    }

    public void LoadAsync(string filename, Callback<object> onLoaded) {
        if (string.IsNullOrEmpty(filename) || onLoaded == null) {
            throw new ArgumentNullException();
        }

        var loadInfo = PoolManager.Instance.GetClass<FileLoadInfo>(filename, onLoaded);
        waitingLoadFiles.Enqueue(loadInfo);
        DoLoadAsync();
    }

    private void DoLoadAsync() {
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
            Log.Error($"[File Manager:DoLoadAsync] load file({loadInfo.filename}) failed! Exception: " + e.Message);

            loadedFiles.Enqueue(loadInfo);
            
            isLoading = false;
            DoLoadAsync();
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
            DoLoadAsync();
        }
    }

    private int Serialize(object value, out byte[] bytes) {
        serializeStrem.SetLength(0);
        serializer.Serialize(serializeStrem, value);
        bytes = serializeStrem.GetBuffer();
        return (int)serializeStrem.Length;
    }

    private object Deserialize(byte[] bytes) {
        MemoryStream stream = new MemoryStream(bytes);
        return deserializer.Deserialize(stream);
    }

    public override void Dispose() {
        while (waitingSaveFiles.Count > 0) {
            var saveInfo = waitingSaveFiles.Dequeue();
            Save(saveInfo.filename, saveInfo.value);
        }
        
        while (isSaving) {
            Log.Warning("wait for save end!");
        }

        GameManager.Instance.RemoveCoroutine(coroutine);
        
        isSaving = true;
        isLoading = true;
        waitingSaveFiles.Clear();
        waitingLoadFiles.Clear();
        savedFiles.Clear();
        loadedFiles.Clear();
        serializeStrem = null;
        serializer = null;
        deserializer = null;
        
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
        
        public object result { get; set; }

        public Callback<object> onLoaded { get; private set; }

        private FileLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            filename = (string) args[0];
            onLoaded = (Callback<object>) args[1];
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