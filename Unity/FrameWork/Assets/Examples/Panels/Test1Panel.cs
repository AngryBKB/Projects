using System.Diagnostics;
using LitJson;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class Test1Panel : Panel {
    private XText content;
    private XButton saveBtn;
    private XButton loadBtn;
    private XRawImage rawImage;
    
    protected override void OnInit() {
        content = transform.Find("Text").GetComponent<XText>();
        saveBtn = transform.Find("Save").GetComponent<XButton>();
        loadBtn = transform.Find("Load").GetComponent<XButton>();
        rawImage = transform.Find("Image").GetComponent<XRawImage>();

        rawImage.LoadTexture("Textures/BackGround/3");

        TestClass value = new TestClass { a = 1, b = true, s = "a" };
        saveBtn.onClick.AddListener(() => {
            FileManager.Instance.SaveAsync("aa/test.txt", value, res => {
                Log.Debug("save done");
                content.text = res.ToString();
            });
        });
        
        loadBtn.onClick.AddListener(() => {
            FileManager.Instance.LoadAsync("aa/test.txt", obj => {
                Log.Debug("load done");
            });
        });

#if !UNITY_EDITOR && UNITY_ANDROID
        SDKManager.Instance.SendUnityMessage(SDKType.Test, "message from unity!!!!!!!!!!!!!!!!", str => Log.Error(str));
#endif
    }
    
    private int i;
    private void Update(){
        content.text = (i++).ToString();

        if (Input.GetKeyDown(KeyCode.U)) {
            UIManager.Instance.CloseUI(UIType.Test1);
        }
    }
}
