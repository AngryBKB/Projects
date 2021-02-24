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
    
        protected override void OnInit() {
            content = transform.Find("Text").GetComponent<XText>();
            saveBtn = transform.Find("Save").GetComponent<XButton>();
            loadBtn = transform.Find("Load").GetComponent<XButton>();
            rawImage = transform.Find("Image").GetComponent<XRawImage>();

            button0 = transform.Find("Button").GetComponent<XButton>();
            button0.onClick.AddListener(async () => {
                button2.onClick.Invoke();

                Log.Debug("start frame Button (1) 1: " + frame);
                var reusable = await PoolManager.Instance.GetObject<GO_Reusable>("Prefabs/Reusables/Image2", args: new Vector3(-300, 0, 0));
                Log.Debug(reusable.name);
                Log.Debug("end frame Button (1) 2: " + frame);
            });
        
            button1 = transform.Find("Button (1)").GetComponent<XButton>();
            button1.onClick.AddListener(() => {
                PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/Image2");
            });
        
            button2 = transform.Find("Button (2)").GetComponent<XButton>();
            button2.onClick.AddListener(async () => {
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
            button3.onClick.AddListener(() => {
                PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/Image2");
            });
        
            Asset asset1 = null, asset2 = null;
            transform.Find("Button (4)").GetComponent<XButton>().onClick.AddListener( async () => {
                num++;
                if (num == 1) {
                    Debug.Log("begin frame: " + frame);
                    Assets.LoadAsync("Materials/UI_Mat").OnComplete += asset11 => {
                        asset1 = asset11;
                        image1.material = asset11.material;
                        Log.Debug("end frame 1: " + frame);
                    };
                
                    //asset2 = Assets.Load("Materials/UI_Mat");

//                Assets.LoadAsync("Materials/UI_Mat").OnComplete += asset22 => {
//                    asset2 = asset22;
//                    image2.material = asset22.material;
//                    Log.Debug("end frame 2: " + frame);
//                };

                    asset2 = await Assets.LoadTask("Materials/UI_Mat");
                    Log.Debug("end frame 2: " + frame);

                    image0.LoadSprite("Sprites/Login/Login", "axe", _ => {
                        Log.Debug("end frame 3: " + frame);
                    }).Forget();
                
                    await UniTask.DelayFrame(1);
                }
            
                if (num == 2) {
                    asset1?.Release();
                }

                if (num == 3) {
                    asset2?.Release();
                }
            });
        }

        private int num;
        private int frame;
        private void Update() {
            frame++;

            if (Input.GetKeyDown(KeyCode.Q)) {
                image0.ImgAsset = null;
            }

            if (Input.GetKeyDown(KeyCode.W)) {
                UIManager.Instance.CloseUI(UIType.Test1);
            }

            if (Input.GetKeyDown(KeyCode.U)) {
                Assets.UnloadUnusedAssets();
            }

            if (Input.GetKeyDown(KeyCode.T)) {
                Game.Instance.LoadScene(new TestScene2());
            }
        }
    }
}
