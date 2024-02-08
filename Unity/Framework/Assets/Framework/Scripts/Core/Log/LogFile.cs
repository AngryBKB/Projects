using System;
using System.IO;
using System.Text;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core
{
    public class LogFile : MonoBehaviour
    {
        [SerializeField]
        private int maxLogFileCount = 10;

        [SerializeField]
        private int maxWriteCount = 10;

        [SerializeField]
        private string fileRootPath = "{UnityEngine.Application.persistentDataPath}/Files/Logs";
        
        private readonly Queue<string> queues = new Queue<string>();
        private readonly StringBuilder builder = new StringBuilder(512);
        private FileStream fileStream;
        private string rootPath;

        private void Awake()
        {
            rootPath = StringEvaluator.Evaluate(fileRootPath);
            if (Directory.Exists(rootPath))
            {
                var files = Directory.GetFiles(rootPath, "*", SearchOption.TopDirectoryOnly);
                if (files.Length > maxLogFileCount)
                {
                    var infos = new FileInfo[files.Length];
                    for (var i = 0; i < files.Length; i++)
                    {
                        infos[i] = new FileInfo(files[i]);
                    }
                    
                    Array.Sort(infos, (a, b) => b.CreationTime.CompareTo(a.CreationTime));
                    for (var i = maxWriteCount; i < infos.Length; i++)
                    {
                        infos[i].Delete();
                    }
                }
            }
            else
            {
                Directory.CreateDirectory(rootPath);
            }
        }

        private void OnEnable()
        {
            var path = $"{rootPath}/log_{DateTime.Now:yyyy_MM_dd_HH_mm_ss}.txt";
            fileStream = new FileStream(path, FileMode.Append, FileAccess.Write);
            Application.logMessageReceivedThreaded += OnReceivedLog;
        }

        private void OnReceivedLog(string log, string stack, UnityEngine.LogType type)
        {
            builder.Append(type);
            builder.Append(':');
            builder.Append(log);
            builder.Append('\n');
            builder.Append(stack);
            builder.Append("\n\n");
            var str = builder.ToString();
            builder.Clear();
            queues.Enqueue(str);
        }

        private void Update()
        {
            if (queues.Count == 0)
            {
                return;
            }
            
            var writeCount = 0;
            while (writeCount < maxWriteCount && queues.Count > 0)
            {
                var str = queues.Dequeue();
                var bytes = Encoding.UTF8.GetBytes(str);
                fileStream.Write(bytes, 0, bytes.Length);
                writeCount += 1;
            }

            if (writeCount > 0)
            {
                fileStream.Flush();
            }
        }

        private void OnDisable()
        {
            Application.logMessageReceivedThreaded -= OnReceivedLog;
        }

        private void OnDestroy()
        {
            Dispose();
        }

        public void Dispose()
        {
            if (fileStream != null)
            {
                fileStream.Dispose();
                fileStream = null;
            }
        }
    }
}