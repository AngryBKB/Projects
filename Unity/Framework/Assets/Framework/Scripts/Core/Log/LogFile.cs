using System;
using System.IO;
using System.Text;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core
{
    [DefaultExecutionOrder(-10000)]
    public class LogFile : MonoBehaviour
    {
        [SerializeField]
        private int maxLogFileCount = 10;

        [SerializeField]
        private int maxWriteCount = 10;

        [SerializeField]
        private string fileRootPath = "{UnityEngine.Application.persistentDataPath}/Files/Logs";
        
        private readonly Queue<string> queues = new Queue<string>();
        private readonly StringBuilder builder = new StringBuilder(1024);
        private string filePath;
        private FileStream fileStream;
        private StreamWriter streamWriter;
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
            
            filePath = StringUtility.Format("{0}/log_{1:yyyy_MM_dd_HH_mm_ss}.txt", rootPath, DateTime.Now);
        }

        private void OnEnable()
        {
            fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            streamWriter = new StreamWriter(fileStream);
            
            Application.logMessageReceivedThreaded += OnReceivedLog;
        }

        private void OnReceivedLog(string log, string stack, LogType type)
        {
            builder.AppendFormat("[{0:HH:mm:ss}]", DateTime.Now);
            builder.AppendFormat("{0}:{1}\n{2}\n\n", type, log, stack);
            queues.Enqueue(builder.ToString());
            builder.Clear();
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
                streamWriter.Write(str);
                writeCount += 1;
            }

            if (writeCount > 0)
            {
                streamWriter.Flush();
            }
        }

        private void OnDisable()
        {
            Application.logMessageReceivedThreaded -= OnReceivedLog;
            Dispose();
        }

        private void OnDestroy()
        {
            Dispose();
        }

        public void Dispose()
        {
            if (streamWriter != null)
            {
                streamWriter.Close();
                streamWriter = null;
            }
            
            if (fileStream != null)
            {
                fileStream.Close();
                fileStream = null;
            }

            filePath = null;
        }
    }
}