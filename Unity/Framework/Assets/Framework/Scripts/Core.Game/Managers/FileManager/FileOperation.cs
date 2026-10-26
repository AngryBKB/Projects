using System;
using System.IO;
using System.Text;
using Framework.Logger;
using Newtonsoft.Json;

namespace Framework.Core.Game
{
    public class FileOperation : Operation
    {
        private readonly string filePath;
        private readonly IEncrypter encrypter;
        private object value;
        private Type type;
        private FileStream stream;
        private byte[] readBuffer;
        private int readCount;
        
        public FileOperation(string filePath, IEncrypter encrypter)
        {
            this.filePath = filePath;
            this.encrypter = encrypter;
        }

        public string GetFilePath()
        {
            return filePath;
        }

        public object GetValue()
        {
            return value;
        }

        public virtual void Save(object v, bool useEncrypt)
        {
            value = v;
            stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            var bytes = new[] { (byte)useEncrypt.GetHashCode() };
            stream.BeginWrite(bytes, 0, bytes.Length, SaveAsyncCallback, bytes[0]);
        }
        
        private void SaveAsyncCallback(IAsyncResult ar)
        {
            try
            {
                stream.EndWrite(ar);
                if (stream.Length == 1)
                {
                    var json = JsonConvert.SerializeObject(value);//JsonMapper.ToJson(value);
                    var bytes = Encoding.UTF8.GetBytes(json);
                    if ((byte)ar.AsyncState == 1)
                    {
                        encrypter.EncryptBytes(ref bytes);
                    }
                
                    stream.BeginWrite(bytes, 0, bytes.Length, SaveAsyncCallback, null);
                }
                else
                {
                    FinishLoad(false);
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
                FailLoad();
            }
        }

        public virtual void Load(Type t)
        {
            if (!File.Exists(filePath))
            {
                isError = true;
                Complete();
                return;
            }

            type = t;
            try
            {
                stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                if (stream.Length < 1)
                {
                    FailLoad();
                    return;
                }

                readBuffer = new byte[stream.Length - 1];
                if (readBuffer.Length == 0)
                {
                    DecodeLoad();
                    return;
                }

                readCount = 0;
                stream.Seek(1, SeekOrigin.Begin);
                BeginRead();
            }
            catch (Exception e)
            {
                Log.Exception(e);
                FailLoad();
            }
        }

        private void BeginRead()
        {
            stream.BeginRead(readBuffer, readCount, readBuffer.Length - readCount, LoadAsyncCallback, null);
        }
        
        private void LoadAsyncCallback(IAsyncResult ar)
        {
            try
            {
                var count = stream.EndRead(ar);
                if (count <= 0)
                {
                    FailLoad();
                    return;
                }

                readCount += count;
                if (readCount < readBuffer.Length)
                {
                    BeginRead();
                    return;
                }

                DecodeLoad();
            }
            catch (Exception e)
            {
                Log.Exception(e);
                FailLoad();
            }
        }

        private void DecodeLoad()
        {
            stream.Seek(0, SeekOrigin.Begin);
            var encrypt = stream.ReadByte() == 1;
            var bytes = readBuffer;
            if (encrypt)
            {
                encrypter.DecryptBytes(ref bytes);
            }

            var json = Encoding.UTF8.GetString(bytes);
            value = JsonConvert.DeserializeObject(json, type);
            FinishLoad(false);
        }

        private void FailLoad()
        {
            FinishLoad(true);
        }

        private void FinishLoad(bool error)
        {
            if (isDone)
            {
                return;
            }

            if (error)
            {
                isError = true;
            }

            if (stream != null)
            {
                stream.Close();
                stream = null;
            }

            Complete();
        }
    }
}