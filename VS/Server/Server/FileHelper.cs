using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Framework.Pool;
using Newtonsoft.Json;

namespace Examples
{
    public static class FileHelper
    {
        private const string Directory = "../../../Files";

        public static string GetFilePath(string fileName)
        {
            return Path.Combine(Directory, fileName);
        }
        
        public static async Task<List<T>> ReadFiles<T>(string fileName)
        {
            var path = Path.Combine(Directory, fileName);
            if (File.Exists(path))
            {
                var file = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                var datas = JsonConvert.DeserializeObject<List<T>>(str);
                file.Close();
                return datas;
            }

            return null;
        }
        
        public static async Task WriteFiles<T>(string fileName, List<T> datas)
        {
            var path = Path.Combine(Directory, fileName);
            var str = JsonConvert.SerializeObject(datas);
            var bytes = Encoding.UTF8.GetBytes(str);
            var file = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.Write);
            await file.WriteAsync(bytes);
            file.Close();
        }
        
        public static async Task WriteFiles<T>(string fileName, IEnumerable<T> datas)
        {
            var temps = ListPool<T>.Get();
            temps.AddRange(datas);
            
            var path = Path.Combine(Directory, fileName);
            var str = JsonConvert.SerializeObject(temps);
            ListPool<T>.Release(temps);

            var bytes = Encoding.UTF8.GetBytes(str);
            var file = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.Write);
            await file.WriteAsync(bytes);
            file.Close();
        }
    }
}