using System;
using System.IO;
using System.Text;
using LitJson;

namespace Framework.Core
{
    public class FileOperation : Operation
    {
        public string filePath { get; }
        public object value { get; private set; }
        public Type type { get; private set; }
        protected IEncrypter encrypter { get; }
        protected FileStream stream;

        public FileOperation(string filePath, IEncrypter encrypter)
        {
            this.filePath = filePath;
            this.encrypter = encrypter;
        }

        public virtual void Save(object v, bool useEncrypt)
        {
            value = v;
            stream = new FileStream(filePath, FileMode.Create);
            var bytes = new[] { (byte)useEncrypt.GetHashCode() };
            stream.BeginWrite(bytes, 0, bytes.Length, SaveAsyncCallback, bytes[0]);
        }
        
        public void SaveAsyncCallback(IAsyncResult ar)
        {
            stream.EndWrite(ar);
            if (stream.Length == 1)
            {
                var json = JsonMapper.ToJson(value);
                var bytes = Encoding.UTF8.GetBytes(json);
                if ((byte)ar.AsyncState == 1)
                {
                    encrypter.EncryptBytes(ref bytes);
                }
                
                stream.BeginWrite(bytes, 0, bytes.Length, SaveAsyncCallback, null);
            }
            else
            {
                stream.Close();
                isDone = true;
            }
        }

        public virtual void Load(Type t)
        {
            if (!File.Exists(filePath))
            {
                isError = true;
                return;
            }

            type = t;
            stream = new FileStream(filePath, FileMode.Open);
            var bytes = new byte[stream.Length - 1];
            stream.Seek(1, SeekOrigin.Begin);
            stream.BeginRead(bytes, 0, bytes.Length, LoadAsyncCallback, bytes);
        }
        
        public void LoadAsyncCallback(IAsyncResult ar)
        {
            stream.EndRead(ar);

            stream.Seek(0, SeekOrigin.Begin);
            var encrypt = stream.ReadByte() == 1;
            var bytes = ar.AsyncState as byte[];
            if (encrypt)
            {
                encrypter.DecryptBytes(ref bytes);
            }
            
            var json = Encoding.UTF8.GetString(bytes);
            value = JsonMapper.ToObject(json, type);
            stream.Close();
            isDone = true;
        }
    }
}