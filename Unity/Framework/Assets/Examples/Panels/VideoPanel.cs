using Framework.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Examples
{
    public class VideoPanel : UI
    {
        public float SkipBtnKeepTime = 3;
        public float SkipBtnDisappearTime = 1;
        
        private VideoPlayer videoPlayer;
        private RawImage rawRenderer;
        private RenderTexture renderTexture;
        private XButton touchBtn;
        private XButton skipBtn;
        private CanvasGroup canvasGroup;

        private Asset asset;
        private float musicVol;
        private float skipBtnKeepTime;
        private float skipBtnDisappearTime;
        
        protected override void OnInit()
        {
            videoPlayer = transform.Find("player").GetComponent<VideoPlayer>();
            rawRenderer = transform.Find("renderer").GetComponent<RawImage>();
            touchBtn = transform.Find("touchBtn").GetComponent<XButton>();
            skipBtn = transform.Find("skipBtn").GetComponent<XButton>();
            canvasGroup = skipBtn.GetComponent<CanvasGroup>();

            renderTexture = RenderTexture.GetTemporary((int)UIRoot.DesignWidth, (int)UIRoot.DesignHeight);

            rawRenderer.color = Color.clear;
            rawRenderer.texture = renderTexture;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = renderTexture;
            
            videoPlayer.loopPointReached += OnPlayEnd;
            videoPlayer.errorReceived += ErrorReceived;

            skipBtnKeepTime = SkipBtnKeepTime;
            skipBtnDisappearTime = SkipBtnDisappearTime;

            musicVol = GameEntry.sound.GetVolume(1);
            if (musicVol > 0)
            {
                GameEntry.sound.SetVolume(1, 0);
            }

            skipBtn.AddListener(() => OnPlayEnd(null));
            touchBtn.AddListener(() =>
            {
                if (skipBtnKeepTime <= 0)
                {
                    skipBtnKeepTime = SkipBtnKeepTime;
                    skipBtnDisappearTime = SkipBtnDisappearTime;
                    canvasGroup.interactable = true;
                    canvasGroup.alpha = 1;
                }
                else
                {
                    skipBtnKeepTime = -1;
                    skipBtnDisappearTime = -2;
                    canvasGroup.alpha = 0;
                    canvasGroup.interactable = false;
                }
            });
            
            asset = GameEntry.resource.LoadAsset(args[0] as string);
            asset.OnComplete += _ =>
            {
                videoPlayer.clip = asset.videoClip;
                rawRenderer.color = Color.white;
            };
        }

        private void Update()
        {
            if (skipBtnDisappearTime < -1)
            {
                return;
            }
            
            if (skipBtnKeepTime > 0)
            {
                skipBtnKeepTime -= Time.deltaTime;
            }
            else
            {
                if (skipBtnDisappearTime > 0)
                {
                    skipBtnDisappearTime -= Time.deltaTime;
                    canvasGroup.alpha = skipBtnDisappearTime / SkipBtnDisappearTime;
                }
                else
                {
                    canvasGroup.interactable = false;
                    canvasGroup.alpha = 0;
                    skipBtnDisappearTime = -2;
                }
            }
        }

        private void ErrorReceived(VideoPlayer player, string message)
        {
            Debug.LogError(message);
            OnPlayEnd(player);
        }

        private void OnPlayEnd(VideoPlayer source)
        {
            CloseSelf();
        }

        protected override bool OnEscape()
        {
            return false;
        }

        protected override void OnClose()
        {
            if (asset != null)
            {
                asset.Release();
                asset = null;
            }

            if (musicVol > 0)
            {
                GameEntry.sound.SetVolume(1, musicVol);
            }

            videoPlayer.loopPointReached -= OnPlayEnd;
            videoPlayer.errorReceived -= ErrorReceived;
            RenderTexture.ReleaseTemporary(renderTexture);
            videoPlayer.targetTexture = null;
            renderTexture = null;
        }
    }
}