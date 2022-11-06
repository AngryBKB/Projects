using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LitJson;
using UnityEngine;

namespace Framework.Core
{
    public sealed class FileManager : Manager, IEncrypter
    {
        [SerializeField]
        private bool useEncrypt;
        [SerializeField]
        private string aesKey = "0123456789abcdefghijklmnoqprstuv";
        [SerializeField]
        private string fileRootPath = "{UnityEngine.Application.persistentDataPath}/Files";
        
        private AES aes;
        public string rootPath { get; private set; }
        private readonly List<FileOperation> ops = new List<FileOperation>();

        public override void Awake()
        {
            base.Awake();
            aes = new AES(aesKey);
            rootPath = StringEvaluator.Evaluate(fileRootPath);
            Directory.CreateDirectory(rootPath);
        }

        public bool Save(string filename, object value)
        {
            try
            {
                var stream = new FileStream($"{rootPath}/{filename}", FileMode.Create);
                stream.WriteByte((byte)useEncrypt.GetHashCode());
                
                var json = JsonMapper.ToJson(value);
                var bytes = Encoding.UTF8.GetBytes(json);
                if (useEncrypt)
                {
                    EncryptBytes(ref bytes);
                }

                stream.Write(bytes, 0, bytes.Length);
                stream.Close();
                return true;
            }
            catch (Exception e)
            {
                Log.Error($"[File Manager:Save] save file failed! Exception: {e.Message}");
                return false;
            }
        }

        public FileOperation SaveAsync(string filename, object value)
        {
            var op = new FileOperation($"{rootPath}/{filename}", this);
            op.Save(value, useEncrypt);
            ops.Add(op);
            return op;
        }

        public T Load<T>(string filename)
        {
            try
            {
                var stream = new FileStream($"{rootPath}/{filename}", FileMode.Open);
                var encrypt = stream.ReadByte() == 1;
                var bytes = new byte[stream.Length - 1];
                var _ = stream.Read(bytes, 0, bytes.Length);
                if (encrypt)
                {
                    DecryptBytes(ref bytes);
                }

                var json = Encoding.UTF8.GetString(bytes);
                return JsonMapper.ToObject<T>(json);
            }
            catch (Exception e)
            {
                Log.Error($"[File Manager:Load] load file failed! Exception: {e.Message}");
                return default;
            }
        }

        public FileOperation LoadAsync<T>(string filename)
        {
            var op = new FileOperation($"{rootPath}/{filename}", this);
            op.Load(typeof(T));
            ops.Add(op);
            return op;
        }

        public override void Update()
        {
            for (var i = ops.Count - 1; i >= 0; i--)
            {
                if (ops[i].isDone || ops[i].isError)
                {
                    ops.RemoveAt(i);
                }
            }
        }

        public void EncryptBytes(ref byte[] bytes)
        {
            bytes = aes.Encrypt(bytes);
        }

        public void DecryptBytes(ref byte[] bytes)
        {
            bytes = aes.Decrypt(bytes);
        }

        public override void Dispose()
        {
            aes = null;
            rootPath = "";
            ops.Clear();
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine("[File Manager]------------------------------------------------");
            foreach (var op in ops)
            {
                builder.AppendLine($"{op.filePath}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}