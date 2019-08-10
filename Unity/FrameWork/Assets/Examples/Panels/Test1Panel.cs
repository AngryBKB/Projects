using System.IO;
using System.Text;
using UnityEngine;

public class Test1Panel : Panel {
    private XText content;
    private XButton saveBtn;
    private XButton loadBtn;

    protected override void OnInit() {
        content = transform.Find("Text").GetComponent<XText>();
        saveBtn = transform.Find("Save").GetComponent<XButton>();
        loadBtn = transform.Find("Load").GetComponent<XButton>();
        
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
        
        BinaryBuffer buffer = new BinaryBuffer(File.ReadAllBytes(PathHelper.AssetBundleMD5FilePath));
        while (buffer.CanRead()) {
            string s = buffer.ReadString();
            s += "-";
            s += buffer.ReadString();

            Log.Debug(s);
        }
    }
    
    private int i;
    private void Update(){
        content.text = (i++).ToString();
    }
}
