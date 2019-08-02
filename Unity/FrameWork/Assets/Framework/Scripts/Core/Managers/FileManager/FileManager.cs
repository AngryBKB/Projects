using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class FileManager : Manager<FileManager> {
    public bool isSaveing { get; private set; }
    public string fileRootPath { get; private set; }

    private MemoryStream writeStream;
    private readonly Queue<FileSaveInfo> waitingSaveFiles = new Queue<FileSaveInfo>();

    private FileManager() {
        
    }

    public override void Init() {
        fileRootPath = PathHelper.FileRootPath;
        Directory.CreateDirectory(fileRootPath);
        writeStream = new MemoryStream();
        isSaveing = false;
    }

    public void Save(string filename, object value) {
        if (string.IsNullOrEmpty(filename) || value == null) {
            throw new ArgumentNullException();
        }
        
        var saveInfo = PoolManager.Instance.GetClass<FileSaveInfo>(filename, value);
        waitingSaveFiles.Enqueue(saveInfo);
        
        DoSave();
    }

    private void DoSave() {
        if (isSaveing || waitingSaveFiles.Count == 0) {
            return;
        }

        isSaveing = true;
        var saveInfo = waitingSaveFiles.Dequeue();
        try {
            string savePath = Path.Combine(fileRootPath + saveInfo.filename);

            int length = Serialize(saveInfo.value, out var bytes);
            FileStream stream = File.Create(savePath);
            stream.BeginWrite(bytes, 0, length, OnSaveEnd, stream);
            
            PoolManager.Instance.ReleaseClass(saveInfo);
        }
        catch (Exception e) {
            Log.Error($"[File Manager:Save] save file({saveInfo.filename}) failed! Exception: " + e.Message);

            isSaveing = false;
            DoSave();
        }
    }

    private void OnSaveEnd(IAsyncResult ar) {
        Stream stream = (Stream) ar.AsyncState;
        stream.Close();

        isSaveing = false;
        DoSave();
    }

    private int Serialize(object value, out byte[] bytes) {
        writeStream.SetLength(0);
        BinaryFormatter formatter = new BinaryFormatter();
        formatter.Serialize(writeStream, value);
        bytes = writeStream.GetBuffer();
        return (int)writeStream.Length;
    }

    public override void Dispose() {
        isSaveing = true;
        writeStream.Close();
        waitingSaveFiles.Clear();

        writeStream = null;
        
        base.Dispose();
    }

    private class FileSaveInfo : ReusableClass {
        public string filename { get; private set; }
        public object value { get; private set; }

        private FileSaveInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            filename = (string) args[0];
            value = args[1];
        }

        protected override void OnUnspawn() {
            filename = "";
            value = null;
        }
    }
}