using System;
using System.IO;
using Cysharp.Threading.Tasks;
using System.Text;
using LitJson;
using UnityEngine;

namespace Framework.Core
{
    public class FileManager : Manager<FileManager>
    {
        private AES aes;
        public string rootPath { get; private set; }

        private FileManager()
        {
        }

        public override void Awake()
        {
            aes = new AES(PathUtility.AESKey);
            rootPath = PathUtility.FileRootPath;
            Directory.CreateDirectory(rootPath);
        }

        public bool Save(string filename, object value)
        {
            if (string.IsNullOrEmpty(filename) || value == null)
            {
                return false;
            }

            try
            {
                var json = JsonMapper.ToJson(value);
                var bytes = Encoding.UTF8.GetBytes(json);
                bytes = aes.Encrypt(bytes);
                
                var path = Path.Combine(rootPath, filename);
                IOUtility.WriteAllBytes(path, bytes);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[File Manager:Save] save file failed! Exception: {e.Message}");
                return false;
            }
        }

        public async UniTask<bool> SaveAsync(string filename, object value, Callback<bool> onSaved = null)
        {
            bool result = await UniTask.RunOnThreadPool(() => Save(filename, value));
            onSaved.SInvoke(result);
            return result;
        }

        public T Load<T>(string filename)
        {
            if (string.IsNullOrEmpty(filename))
            {
                return default;
            }

            try
            {
                var path = Path.Combine(rootPath, filename);
                var bytes = IOUtility.ReadAllBytes(path);
                bytes = aes.Decrypt(bytes);
                var json = Encoding.UTF8.GetString(bytes);
                return JsonMapper.ToObject<T>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[File Manager:Load] load file failed! Exception: {e.Message}");
                return default;
            }
        }

        public async UniTask<T> LoadAsync<T>(string filename, Callback<T> onLoaded = null)
        {
            var result = await UniTask.RunOnThreadPool(() => Load<T>(filename));
            onLoaded.SInvoke(result);
            return result;
        }

        public override void Dispose()
        {
            aes = null;
            rootPath = "";
            base.Dispose();
        }
    }
}