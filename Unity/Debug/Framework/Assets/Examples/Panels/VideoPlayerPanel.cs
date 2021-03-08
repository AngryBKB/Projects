using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Examples
{
    public class VideoPlayerPanel : Panel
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
        private bool pauseBgm;
        private float skipBtnKeepTime;
        private float skipBtnDisappearTime;
        
        protected override async void OnInit()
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

            skipBtnKeepTime = SkipBtnKeepTime;
            skipBtnDisappearTime = SkipBtnDisappearTime;
            
            asset = await Assets.LoadAssetTask(args[0] as string);
            videoPlayer.clip = asset.videoClip;
            rawRenderer.color = Color.white;

            pauseBgm = AudioManager.Instance.PauseBGM;
            if (!pauseBgm)
            {
                AudioManager.Instance.PauseBGM = true;
            }
            
            videoPlayer.loopPointReached += OnPlayEnd;
            videoPlayer.errorReceived += ErrorReceived;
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
                    canvasGroup.alpha = Mathf.Lerp(0, 1, skipBtnDisappearTime / SkipBtnDisappearTime);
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
            
            if (!pauseBgm)
            {
                AudioManager.Instance.PauseBGM = false;
            }

            videoPlayer.loopPointReached -= OnPlayEnd;
            videoPlayer.errorReceived -= ErrorReceived;
            RenderTexture.ReleaseTemporary(renderTexture);
            videoPlayer.targetTexture = null;
            renderTexture = null;
        }
    }
}