using System.IO;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Framework.Core.Game;

namespace Examples
{
    public class DownloadUI : UIBase
    {
        private Slider slider;
        private TextMeshProUGUI speed;
        private TextMeshProUGUI progress;
        private Button pauseBtn;
        private XTextMeshProUGUI pauseTxt;
        private Button startBtn;
        private Button closeBtn;
        private TMP_InputField inputField;
        
        private ulong lastDownloadedBytes;
        private DownloadRequest request;
        private float time;

        protected override void OnInit()
        {
            base.OnInit();
            slider = transform.Find("slider").GetComponent<Slider>();
            speed = transform.Find("speed").GetComponent<TextMeshProUGUI>();
            progress = transform.Find("progress").GetComponent<TextMeshProUGUI>();
            inputField = transform.Find("inputField").GetComponent<TMP_InputField>();
            startBtn = transform.Find("startBtn").GetComponent<Button>();
            pauseBtn = transform.Find("pauseBtn").GetComponent<Button>();
            pauseTxt = transform.Find("pauseBtn/XText").GetComponent<XTextMeshProUGUI>();
            closeBtn = transform.Find("closeBtn").GetComponent<Button>();

            pauseTxt.text = GameContext.localization.Get("Pause");
            pauseBtn.interactable = false;
            startBtn.AddListener(OnStart);
            pauseBtn.AddListener(OnPause);
            closeBtn.AddListener(CloseUI);
        }

        private void Update()
        {
            if (request == null)
            {
                return;
            }

            //request.Update();
            
            slider.value = request.downloadProgress;
            progress.text = $"{GameUtility.GetDisplaySize(request.GetDownloadedBytes())}/{GameUtility.GetDisplaySize(request.GetDownloadSize())}";

            time -= Time.deltaTime;
            if (time <= 0)
            {
                var downloadedBytes = request.GetDownloadedBytes();
                speed.text = $"{GameUtility.GetDisplaySize(downloadedBytes - lastDownloadedBytes, "--")}/s";
                lastDownloadedBytes = downloadedBytes;
                time += 1;
            }
        }

        private void OnStart()
        {
            if (request == null)
            {
                // http://192.168.24.65:7788/Framework/test2.rar
                // http://download.unitychina.cn/download_unity/0a5ca18544bf/TargetSupportInstaller/UnitySetup-WebGL-Support-for-Editor-2021.3.11f1.exe
                var url = inputField.text;
                request = Downloader.current.Download(url, PathUtility.Combine(GameContext.file.rootPath, Path.GetFileName(url)));
                request.onComplete += OnDownloadComplete;

                lastDownloadedBytes = request.GetDownloadedBytes();
                request.Start();
                
                startBtn.interactable = false;
                pauseBtn.interactable = true;
            }
        }

        private void OnDownloadComplete(Operation _)
        {
            ClearRequest();
            
            startBtn.interactable = true;
            pauseBtn.interactable = false;
        }

        private void OnPause()
        {
            if (request != null)
            {
                if (request.GetState() == DownloadState.Downloading)
                {
                    request.Pause();
                    pauseTxt.text = GameContext.localization.Get("Resume");
                }
                else if (request.GetState() == DownloadState.Paused)
                {
                    request.UnPause();
                    pauseTxt.text = GameContext.localization.Get("Pause");
                }
            }
        }

        private void ClearRequest()
        {
            if (request != null)
            {
                request.Dispose();
                request = null;
            }
        }

        private void OnDestroy()
        {
            ClearRequest();
        }
    }
}