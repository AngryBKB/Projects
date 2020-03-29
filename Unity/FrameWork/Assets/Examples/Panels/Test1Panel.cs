using Framework.Core;
using UnityEngine;

using ResourcesManager = Framework.Core.ResourcesManager;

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
            PoolManager.Instance.GetObject("Prefabs/Reusables/Image", new Vector3(-300, 0, 0));
        });
        
        button1 = transform.Find("Button (1)").GetComponent<XButton>();
        button1.onClick.AddListener(() => {
            PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/Image");
        });
        
        button2 = transform.Find("Button (2)").GetComponent<XButton>();
        button2.onClick.AddListener(() => {
            PoolManager.Instance.GetObject("Prefabs/Reusables/Image2", new Vector3(300, 0, 0));
        });
        
        button3 = transform.Find("Button (3)").GetComponent<XButton>();
        button3.onClick.AddListener(() => {
            PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/Image2");
        });
        
        transform.Find("Button (4)").GetComponent<XButton>().onClick.AddListener(() => {
            num++;
            if (num == 1) {
                Debug.Log("begin frame: " + frame);

                ResourcesManager.Instance.LoadSubAssetAsync<Sprite>("Sprites/Login/Login", "apple", sprite => {
                    Debug.Log("end frame: " + frame);
                    image0.sprite = sprite as Sprite;
                });
                
                ResourcesManager.Instance.LoadSubAssetAsync<Sprite>("Sprites/Login/Login", "axe", sprite => {
                    Debug.Log("end frame: " + frame);
                    image1.sprite = sprite as Sprite;
                });
                
                ResourcesManager.Instance.LoadAssetAsync<Material>("Sprites/Login/Login_mat", material => {
                    Debug.Log("end frame: " + frame);
                    image2.material = material as Material;
                });

                ResourcesManager.Instance.LoadAssetAsync<Texture>("Sprites/Login/Login", texture => {
                    Debug.Log("end frame: " + frame);
                    rawImage0.texture = texture as Texture;
                });
            }

            if (num == 2) {
                ResourcesManager.Instance.UnloadAsset(image0.sprite);
                image0.sprite = null;
            }

            if (num == 3) {
                ResourcesManager.Instance.UnloadAsset(image1.sprite);
                image1.sprite = null;

            }

            if (num == 4) {
                ResourcesManager.Instance.UnloadAsset(image2.material);
                image2.material = null;
            }

            if (num == 5) {
                ResourcesManager.Instance.UnloadAsset(rawImage0.texture);
                rawImage0.texture = null;
            }
        });

        //rawImage.Load("Textures/BackGround/3", _ => rawImage.gameObject.SetActive(true));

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
        SDKManager.Instance.SendUnityMessage(SDKType.Test, "message from unity!!!!!!!!!!!!!!!!", str => Log.Error(str));
#endif
    }

    private int num;
    private int frame;
    private void Update() {
        frame++;

        if (Input.GetKeyDown(KeyCode.Q)) {
            rawImage.UnloadTexture();
        }

        if (Input.GetKeyDown(KeyCode.W)) {
            UIManager.Instance.CloseUI(UIType.Test1);
        }
    }
}
