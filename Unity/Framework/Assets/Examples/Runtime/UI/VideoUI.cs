using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.Logger;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using Framework.Core.Game;

namespace Examples
{
    public class VideoUI : UIBase
    {
        public float skipBtnKeepTime = 3;
        public float skipBtnDisappearTime = 1;
        
        private VideoPlayer videoPlayer;
        private RawImage rawRenderer;
        private RenderTexture renderTexture;
        private XButton touchBtn;
        private XButton skipBtn;
        private CanvasGroup canvasGroup;

        private Asset asset;
        private float musicVol;
        private float skipBtnKeepTimer;
        private float skipBtnDisappearTimer;
        
        protected override void OnInit()
        {
            videoPlayer = transform.Find("player").GetComponent<VideoPlayer>();
            rawRenderer = transform.Find("renderer").GetComponent<RawImage>();
            touchBtn = transform.Find("touchBtn").GetComponent<XButton>();
            skipBtn = transform.Find("skipBtn").GetComponent<XButton>();
            canvasGroup = skipBtn.GetComponent<CanvasGroup>();

            renderTexture = RenderTexture.GetTemporary((int)UIRoot.DesignWidth, (int)UIRoot.DesignHeight);
            rawRenderer.texture = renderTexture;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = renderTexture;
            
            videoPlayer.loopPointReached += OnPlayEnd;
            videoPlayer.errorReceived += ErrorReceived;

            skipBtnKeepTimer = skipBtnKeepTime;
            skipBtnDisappearTimer = skipBtnDisappearTime;

            musicVol = GameEntry.sound.GetVolume(1);
            if (musicVol > 0)
            {
                GameEntry.sound.SetVolume(1, 0);
            }

            skipBtn.AddListener(() => OnPlayEnd(null));
            touchBtn.AddListener(() =>
            {
                if (skipBtnKeepTimer <= 0)
                {
                    skipBtnKeepTimer = skipBtnKeepTime;
                    skipBtnDisappearTimer = skipBtnDisappearTime;
                    canvasGroup.blocksRaycasts = true;
                    canvasGroup.alpha = 1;
                }
                else
                {
                    skipBtnKeepTimer = -1;
                    skipBtnDisappearTimer = -2;
                    canvasGroup.alpha = 0;
                    canvasGroup.blocksRaycasts = false;
                }
            });
        }
        
        public override async UniTask OnInitAsync()
        {
            asset = Assets.current.LoadAssetAsync<VideoClip>(op.args[0] as string);
            await asset;
            
            videoPlayer.clip = asset.videoClip;
            videoPlayer.Play();
            await UniTask.Delay(200, true);
        }

        private void Update()
        {
            if (skipBtnDisappearTimer < -1)
            {
                return;
            }
            
            if (skipBtnKeepTimer > 0)
            {
                skipBtnKeepTimer -= Time.deltaTime;
            }
            else
            {
                if (skipBtnDisappearTimer > 0)
                {
                    skipBtnDisappearTimer -= Time.deltaTime;
                    canvasGroup.alpha = skipBtnDisappearTimer / skipBtnDisappearTime;
                }
                else
                {
                    canvasGroup.blocksRaycasts = false;
                    canvasGroup.alpha = 0;
                    skipBtnDisappearTimer = -2;
                }
            }
        }

        private void ErrorReceived(VideoPlayer player, string message)
        {
            Log.Error(message);
            OnPlayEnd(player);
        }

        private void OnPlayEnd(VideoPlayer source)
        {
            CloseUI();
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