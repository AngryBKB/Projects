using System;
using System.Text;
using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;

namespace Examples {
    public class Test1Panel : Panel {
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
        
        protected override void OnInit() {
            content = transform.Find("Text").GetComponent<XText>();
            saveBtn = transform.Find("Save").GetComponent<XButton>();
            loadBtn = transform.Find("Load").GetComponent<XButton>();
            rawImage = transform.Find("Image").GetComponent<XRawImage>();

            button0 = transform.Find("Button").GetComponent<XButton>();
            button0.AddListener(async () => {
                button2.onClick.Invoke();

                Log.Debug("start frame Button (1) 1: " + frame);
                var reusable = await PoolManager.Instance.GetObject<GO_Reusable>("Prefabs/Reusables/Image2", args: new Vector3(-300, 0, 0));
                Log.Debug(reusable.name);
                Log.Debug("end frame Button (1) 2: " + frame);
            });
        
            button1 = transform.Find("Button (1)").GetComponent<XButton>();
            button1.AddListener(() => {
                PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/Image2");
            });
        
            button2 = transform.Find("Button (2)").GetComponent<XButton>();
            button2.AddListener(async () => {
//            Log.Debug("start frame Button (2) 1: " + frame);
//            var go = await PoolManager.Instance.GetObject("Prefabs/Reusables/GO2", args : new Vector3(300, 0, 0));
//            Log.Debug(go.name);
//            Log.Debug("end frame Button (2) 1: " + frame);
                Log.Debug("start frame Button (2) 1: " + frame);
                var reusable = await PoolManager.Instance.GetObject<GO_Reusable>("Prefabs/Reusables/Image2", args: new Vector3(-300, 0, 0));
                Log.Debug(reusable.name);
                Log.Debug("end frame Button (2) 2: " + frame);
            });
        
            button3 = transform.Find("Button (3)").GetComponent<XButton>();
            button3.AddListener(() => {
                PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/Image2");
            });
        
           // Asset asset1 = null;//, asset2 = null;
            var builder = new StringBuilder();
//            for (int i = 0; i < 500; i++) {
//                builder.Append(i.ToString());
//            }
               
            var testClass = new TestClass {a = 1, b = true, s = builder.ToString()};
            transform.Find("Button (4)").GetComponent<XButton>().AddListener(async () => {
                num++;

                switch (num) {
                    case 1: {
                        Log.Debug("start frame: " + frame);
                        await rawImage2.LoadTexture($"{PathUtility.ServerPath}/Files/Images/20_thumbnail.png");
                        Log.Debug("end frame: " + frame);
                    } 
                        break;
                    case 2: {
                        await image2.LoadSprite($"{PathUtility.ServerPath}/Files/Images/20_thumbnail.png", "");
                    }
                        break;
                    case 3: {
                        rawImage2.TexAsset = null;
                        image2.ImgAsset = null;
                    }
                        break;
                    default: {
                        
                    }
                        break;
                }
                
                await UniTask.NextFrame();
            });

            rawImage.LoadTexture("Textures/BackGround/1").Forget();
            //TimerManager.Instance.AddTimer(TimerCall1, 1, 1, false);
            //TimerManager.Instance.AddTimer(TimerCall2, 0.5f, 1, false);
        }

        private static void TimerCall1() {
            Log.Error($"time call1: {Time.unscaledTime:f2}");
        }
        
        private static void TimerCall2() {
            Log.Error($"time call2: {Time.unscaledTime:f2}");
        }

        public override void AcceptMessage(Enum from, object arg) {
            Log.Debug(from + "--" + arg);
        }

        private int num;
        private int frame;
        private void Update() {
            frame += 10000000;

            if (Input.GetKeyDown(KeyCode.Q)) {
                image0.ImgAsset = null;
            }

            if (Input.GetKeyDown(KeyCode.W)) {
                UIManager.Instance.CloseUI(UIType.Test1);
            }

            if (Input.GetKeyDown(KeyCode.U)) {
                Assets.UnloadUnusedAssets();
                //Time.timeScale = 0.1f;
            }

            if (Input.GetKeyDown(KeyCode.T)) {
                SceneManager.Instance.LoadScene(new TestScene2()).Forget();
            }

            frameTxt.text = frame.ToString();
        }

        protected override void OnClose() {
            TimerManager.Instance.RemoveTimer(TimerCall1);
            TimerManager.Instance.RemoveTimer(TimerCall2);
            base.OnClose();
        }
    }
}
