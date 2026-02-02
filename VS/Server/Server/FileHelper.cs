using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Examples
{
    public static class FileHelper
    {
        public static async Task<List<T>> ReadFiles<T>(string path)
        {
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
        
        public static async Task WriteFiles<T>(string path, List<T> datas)
        {
            var str = JsonConvert.SerializeObject(datas);
            var bytes = Encoding.UTF8.GetBytes(str);
            var file = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.Write);
            await file.WriteAsync(bytes);
            file.Close();
        }
    }
}