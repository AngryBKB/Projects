using System.IO;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class DownloadPanel : UI
    {
        private Slider slider;
        private Text speed;
        private Text progress;
        private Button pauseBtn;
        private Text pauseTxt;
        private Button startBtn;
        private Button closeBtn;
        private InputField inputField;
        
        private ulong lastDownloadedBytes;
        private DownloadRequest request;
        private float time;

        protected override void OnInit()
        {
            base.OnInit();
            slider = transform.Find("slider").GetComponent<Slider>();
            speed = transform.Find("speed").GetComponent<Text>();
            progress = transform.Find("progress").GetComponent<Text>();
            inputField = transform.Find("inputField").GetComponent<InputField>();
            startBtn = transform.Find("startBtn").GetComponent<Button>();
            pauseBtn = transform.Find("pauseBtn").GetComponent<Button>();
            pauseTxt = transform.Find("pauseBtn/XText").GetComponent<Text>();
            closeBtn = transform.Find("closeBtn").GetComponent<Button>();

            pauseTxt.text = GameEntry.localization.Get("Pause");
            pauseBtn.interactable = false;
            startBtn.AddListener(OnStart);
            pauseBtn.AddListener(OnPause);
            closeBtn.AddListener(CloseSelf);
        }

        private void Update()
        {
            if (request == null)
            {
                return;
            }

            request.Update();
            
            slider.value = request.downloadProgress;
            progress.text = $"{GetDisplaySize(request.GetDownloadedBytes())}/{GetDisplaySize(request.GetDownloadSize())}";

            time -= Time.deltaTime;
            if (time <= 0)
            {
                var downloadedBytes = request.GetDownloadedBytes();
                speed.text = $"{GetDisplaySize(downloadedBytes - lastDownloadedBytes)}/s";
                lastDownloadedBytes = downloadedBytes;
                time = 1;
            }
        }

        private void OnStart()
        {
            if (request == null)
            {
                // http://192.168.24.65:7788/Framework/test2.rar
                // http://download.unitychina.cn/download_unity/0a5ca18544bf/TargetSupportInstaller/UnitySetup-WebGL-Support-for-Editor-2021.3.11f1.exe
                var url = inputField.text;
                request = new DownloadRequest(url, $"{GameEntry.file.rootPath}/{Path.GetFileName(url)}");
                lastDownloadedBytes = request.GetDownloadedBytes();
                request.Start();
                
                startBtn.interactable = false;
                pauseBtn.interactable = true;
            }
        }

        private void OnPause()
        {
            if (request != null)
            {
                if (request.GetState() == DownloadState.Downloading)
                {
                    request.Pause();
                    pauseTxt.text = GameEntry.localization.Get("Resume");
                }
                else if (request.GetState() == DownloadState.Paused)
                {
                    request.UnPause();
                    pauseTxt.text = GameEntry.localization.Get("Pause");
                }
            }
        }
        
        private static string GetDisplaySize(float value)
        {
            if (value > 1048576)
            {
                return $"{value / 1048576:f1}MB";
            }

            if (value > 1024)
            {
                return $"{value / 1024:f1}KB";
            }

            if (value > 0)
            {
                return $"{value:f1}B";

            }

            return "--";
        }

        private void OnDestroy()
        {
            if (request != null)
            {
                request.Dispose();
                request = null;
            }
        }
    }
}