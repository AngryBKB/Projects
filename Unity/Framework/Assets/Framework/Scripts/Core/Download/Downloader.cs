using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class Downloader : MonoBehaviour
    {
        private readonly List<DownloadRequest> requests = new List<DownloadRequest>();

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
            if (requests.Count == 0)
            {
                return;
            }
            
            for (var i = 0; i < requests.Count; i++)
            {
                var request = requests[i];
                request.Update();
                if (request.isDone)
                {
                    requests.RemoveAt(i);
                    i -= 1;
                }
            }
        }

        public void Add(DownloadRequest request)
        {
            requests.Add(request);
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

        private void OnDisable()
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
        }
    }
}