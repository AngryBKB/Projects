using System;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core
{
    public class Downloader : MonoBehaviour
    {
        private readonly List<DownloadRequest> requests = new List<DownloadRequest>();

        public static Downloader current { get; private set; }

        private void Awake()
        {
            if (current != null)
            {
                throw new Exception("Assets instance is already set!");
            }
            
            current = this;
        }
        
        public DownloadRequest Download(string url, string savePath, ulong size = 0, string crc = null)
        {
            var request = FindRequest(url);
            if (request == null)
            {
                request = new DownloadRequest(url, savePath, size, crc);
                requests.Add(request);
            }

            return request;
        }

        private void Update()
        {
            var count = requests.Count;
            if (count == 0)
            {
                return;
            }

            var deltaTime = Time.deltaTime;
            for (var i = count - 1; i >= 0; i--)
            {
                var request = requests[i];
                request.Update(deltaTime);
                if (request.isDisposed || request.isDone)
                {
                    requests.RemoveAt(i);
                }
            }
        }

        public void Add(DownloadRequest request)
        {
            if (!requests.Contains(request))
            {
                requests.Add(request);
            }
            else
            {
                Log.WarningFormat("Already exist request:{0}", request.GetUrl());
            }
        }

        public void Remove(DownloadRequest request)
        {
            requests.Remove(request);
        }

        public DownloadRequest FindRequest(string url)
        {
            foreach (var request in requests)
            {
                if (request.GetUrl() == url)
                {
                    return request;
                }
            }

            return null;
        }

        private void OnDestroy()
        {
            Dispose();
        }

        public void Dispose()
        {
            foreach (var request in requests)
            {
                request.Dispose();
            }
            
            requests.Clear();
            current = null;
        }
    }
}