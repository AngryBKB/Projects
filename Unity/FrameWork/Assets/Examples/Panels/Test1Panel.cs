using Framework.Core;
using UnityEngine;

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
        button0.onClick.AddListener(() => {
            PoolManager.Instance.GetObject<GO_Reusable>("Prefabs/Reusables/Image", reusable =>
                {
                }, args: new Vector3(-300, 0, 0));
        });
        
        button1 = transform.Find("Button (1)").GetComponent<XButton>();
        button1.onClick.AddListener(() => {
            PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/Image");
        });
        
        button2 = transform.Find("Button (2)").GetComponent<XButton>();
        button2.onClick.AddListener(() => {
            PoolManager.Instance.GetObject("Prefabs/Reusables/GO2", go =>
            {
            }, args : new Vector3(300, 0, 0));
        });
        
        button3 = transform.Find("Button (3)").GetComponent<XButton>();
        button3.onClick.AddListener(() => {
            PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/GO2");
        });
        
        Asset asset1 = null, asset2 = null;
        transform.Find("Button (4)").GetComponent<XButton>().onClick.AddListener(() => {
            num++;
            if (num == 1) {
                Debug.Log("begin frame: " + frame);

                Assets.LoadAsync<Material>("Materials/UI_Mat", asset =>
                {
                    asset1 = asset;
                    image0.material = asset.material;
                    Debug.Log("end frame: " + frame);
                });

                //image0.LoadSprite("Sprites/Login/Login", "axe", _ =>
                //{
                    //Log.Error(image0.sprite.name);
                //});
            }
            
            if (num == 2) {
                asset1?.Release();
            }

            if (num == 3) {
                asset2?.Release();
            }
        });

        // rawImage.LoadTexture("Textures/BackGround/5", _ => {
        //     rawImage.gameObject.SetActive(true);
        // });

        // TestClass value = new TestClass { a = 1, b = true, s = "a" };
        // saveBtn.onClick.AddListener(() => {
        //     FileManager.Instance.SaveAsync("aa/test.txt", value, res => {
        //         Log.Debug("save done");
        //         content.text = res.ToString();
        //     });
        // });
        //
        // loadBtn.onClick.AddListener(() => {
        //     FileManager.Instance.LoadAsync("aa/test.txt", obj => {
        //         Log.Debug("load done");
        //     });
        // });


#if !UNITY_EDITOR && UNITY_ANDROID
        //SDKManager.Instance.SendUnityMessage(SDKType.Test, "message from unity!!!!!!!!!!!!!!!!", str => Log.Error(str));
#endif
    }

    private int num;
    private int frame;
    private void Update() {
        frame++;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            //AudioManager.Instance.MuteBGM = true;
            image0.ImgAsset = null;
        }

        if (Input.GetKeyDown(KeyCode.W)) {
            UIManager.Instance.CloseUI(UIType.Test1);
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            //Assets.UnloadUnusedAssets();
        }

        if (Input.GetKeyDown(KeyCode.T)) {
            Game.Instance.LoadScene(new TestScene2());
        }

        if (Input.GetKeyDown(KeyCode.B)) {
            Log.Error(Game.Instance.frame);
            var asset = Assets.Load<GameObject>("Cube1");
            Instantiate(asset.prefab);
        }
    }
}
