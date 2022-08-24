using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class Test1Panel : Panel
    {
        private XText content;
        private XButton saveBtn;
        private XButton loadBtn;
        private XRawImage rawImage;

        public XImage image0;
        public XImage image1;
        public XImage image2;

        public XRawImage rawImage0;
        public XRawImage rawImage1;
        public XRawImage rawImage2;

        public XButton button0;
        public XButton button1;
        public XButton button2;
        public XButton button3;
        public XText frameTxt;

        public XButton settingBtn;
        public XButton playBtn;
        public XButton battleBtn;

        protected override void OnInit()
        {
            content = transform.Find("Text").GetComponent<XText>();
            rawImage = transform.Find("Image").GetComponent<XRawImage>();

            button0 = transform.Find("Button").GetComponent<XButton>();
            button0.AddListenerAsync(async () =>
            {
                Debug.Log($"start frame Button (1) 1: {frame}");
                var reusable = await GameEntry.pool.GetObjectAsync<GO_Reusable>("Prefabs/Reusables/Image2.prefab", args: new Vector3(-300, 0, 0));
                Debug.Log($"end frame Button (1) 2: {frame} {reusable.name}");
            });

            button1 = transform.Find("Button (1)").GetComponent<XButton>();
            button1.AddListener(() => { GameEntry.pool.ClearObjectPool("Prefabs/Reusables/Image2.prefab"); });

            button2 = transform.Find("Button (2)").GetComponent<XButton>();
            button2.AddListenerAsync(async () =>
            {
                Debug.Log($"start frame Button (2) 1: {frame}");
                var reusable = await GameEntry.pool.GetObjectAsync<GO_Reusable>("Prefabs/Reusables/Image2.prefab", args: new Vector3(-300, 0, 0));
                Debug.Log($"end frame Button (2) 2: {frame} {reusable.name}");
            });

            button3 = transform.Find("Button (3)").GetComponent<XButton>();
            button3.AddListener(() => { GameEntry.pool.ClearObjectPool("Prefabs/Reusables/Image2.prefab"); });

            transform.Find("Button (4)").GetComponent<XButton>().AddListenerAsync(async () =>
            {
                num++;
                switch (num)
                {
                    case 1:
                    {
                        Debug.Log($"start frame: {frame}");
                        await rawImage2.LoadTexture($"{PathUtility.ServerPath}/Files/Images/20_thumbnail.png");
                        Debug.Log($"end frame: {frame}");
                    }
                        break;
                    case 2:
                    {
                        await image2.LoadSprite($"{PathUtility.ServerPath}/Files/Images/20_thumbnail.png", "");
                    }
                        break;
                    case 3:
                    {
                        rawImage2.TexAsset = null;
                        image2.ImgAsset = null;
                    }
                        break;
                    default:
                    {
                    }
                        break;
                }

                await UniTask.NextFrame();
            });

            //rawImage.LoadTexture("Textures/BackGround/1").Forget();
            //TimerManager.Instance.AddTimer(TimerCall1, 1, 1, false);
            //TimerManager.Instance.AddTimer(TimerCall2, 0.5f, 1, false);

            settingBtn.AddListener(() => GameEntry.ui.OpenUI(UIType.Setting));
            playBtn.AddListener(() => GameEntry.ui.OpenUI(UIType.VideoPlayer, "Videos/Dota 2.mp4"));
            battleBtn.AddListener(() => GameEntry.scene.LoadScene<BattleScene>().Forget());
            image0.transform.DOLocalMoveX(-250, 1);

            var config = GameEntry.config.Get<TestConfig>(1);
            Debug.Log(config);

            Assets.LoadAsset("NewAudioMixer.mixer");
        }

        private static void TimerCall1()
        {
            Debug.LogError($"time call1: {Time.unscaledTime:f2}");
        }

        private static void TimerCall2()
        {
            Debug.LogError($"time call2: {Time.unscaledTime:f2}");
        }

        public override void AcceptMessage(Enum from, object arg)
        {
            Debug.Log($"{from}--{arg}");
        }

        private int num;
        private int frame;

        private void Update()
        {
            frame++;

            if (Input.GetKeyDown(KeyCode.Q))
            {
                image0.ImgAsset = null;
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                CloseSelf();
            }

            if (Input.GetKeyDown(KeyCode.U))
            {
                Assets.UnloadUnusedAssets();
            }

//            if (Input.GetKeyDown(KeyCode.T))
//            {
//                SceneManager.Instance.LoadScene<BattleScene>().Forget();
//            }

            frameTxt.text = "";// frame.ToString();
        }

        protected override void OnClose()
        {
            GameEntry.timer.RemoveTimer(TimerCall1);
            GameEntry.timer.RemoveTimer(TimerCall2);
            base.OnClose();
        }
    }
}
