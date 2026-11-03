using System;
using System.IO;
using System.Text;
using Framework.Logger;
using UnityEngine;
using LogType = UnityEngine.LogType;

namespace Framework.Core
{
    [DefaultExecutionOrder(-10000)]
    public class LogFile : MonoBehaviour
    {
        [SerializeField]
        private int maxLogFileCount = 10;
        
        [SerializeField, Min(1)]
        private int bufferThreshold = 10;
        
        [SerializeField, Min(1)]
        private float flushInterval = 5;

        [SerializeField]
        private string fileRootPath = "{UnityEngine.Application.persistentDataPath}/Files/Logs";
        
        private float flushTime;
        private FileLogger fileLogger;

        private void Awake()
        {
            var rootPath = StringEvaluator.Evaluate(fileRootPath);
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
                    for (var i = maxLogFileCount; i < infos.Length; i++)
                    {
                        infos[i].Delete();
                    }
                }
            }
            else
            {
                Directory.CreateDirectory(rootPath);
            }
            
            var fileName = StringUtility.Format("log_{0:yyyy_MM_dd_HH_mm_ss}.txt", DateTime.Now);
            fileLogger = new FileLogger(rootPath, fileName, bufferThreshold);
        }

        private void OnEnable()
        {
            Application.logMessageReceivedThreaded += OnReceivedLog;
        }

        private void OnReceivedLog(string log, string stack, LogType type)
        {
            var message = string.Format("{0}\n{1}", log, stack);
            var entry = new LogEntry(LogTypeConverter.FromUnityLogType(type), message, null, null, DateTime.Now);
            fileLogger.Log(entry);
        }

        private void Update()
        {
            flushTime += Time.deltaTime;
            if (flushTime >= flushInterval)
            {
                flushTime = 0;
                Flush();
            }
        }

        private void Flush()
        {
            fileLogger.Flush();
        }

        private void OnDisable()
        {
            Application.logMessageReceivedThreaded -= OnReceivedLog;
            Flush();
        }

        private void OnDestroy()
        {
            if (fileLogger != null)
            {
                fileLogger.Dispose();
                fileLogger = null;
            }
        }
    }
}