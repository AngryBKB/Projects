using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Logger;
using Newtonsoft.Json;
using UnityEngine;
using Framework.Cryptography;

namespace Framework.Core.Game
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

        private void Awake()
        {
            aes = new AES(aesKey);
            rootPath = StringEvaluator.Evaluate(fileRootPath);
            Directory.CreateDirectory(rootPath);
        }

        public bool Save(string filename, object value)
        {
            try
            {
                using var stream = new FileStream($"{rootPath}/{filename}", FileMode.Create);
                stream.WriteByte((byte)useEncrypt.GetHashCode());

                var json = JsonConvert.SerializeObject(value);
                var bytes = Encoding.UTF8.GetBytes(json);
                if (useEncrypt)
                {
                    EncryptBytes(ref bytes);
                }

                stream.Write(bytes, 0, bytes.Length);
                return true;
            }
            catch (Exception e)
            {
                Log.ErrorFormat("save file failed! Exception: {0}", e.Message);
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
                using var stream = new FileStream($"{rootPath}/{filename}", FileMode.Open);
                var encrypt = stream.ReadByte() == 1;
                if (stream.Length >= 1)
                {
                    var bytes = new byte[stream.Length - 1];
                    var _ = stream.Read(bytes, 0, bytes.Length);
                    if (encrypt)
                    {
                        DecryptBytes(ref bytes);
                    }

                    var json = Encoding.UTF8.GetString(bytes);
                    return JsonConvert.DeserializeObject<T>(json);
                }

                return default;
            }
            catch (Exception e)
            {
                Log.ErrorFormat("load file failed! Exception: {0}", e.Message);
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

        private void Update()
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

        protected internal override void OnDispose()
        {
            aes.Dispose();
            aes = null;
            rootPath = "";
            ops.Clear();
        }

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendLine("File Manager:");
            foreach (var op in ops)
            {
                builder.AppendLine(op.GetFilePath());
            }
        }
#endif
    }
}