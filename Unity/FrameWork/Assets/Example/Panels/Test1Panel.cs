using System.Collections.Generic;

public class Test1Panel : Panel {
    private XText content;
    private XButton saveBtn;
    private XButton loadBtn;

    protected override void OnInit() {
        content = transform.Find("Text").GetComponent<XText>();
        saveBtn = transform.Find("Save").GetComponent<XButton>();
        loadBtn = transform.Find("Load").GetComponent<XButton>();
        
        saveBtn.onClick.AddListener(() => {
            FileManager.Instance.Save("aa/test.txt", new Dictionary<string, string> {["aa"] = "cd"}, res => content.text = res.ToString());
        });
        
        loadBtn.onClick.AddListener(() => {
            FileManager.Instance.Load("aa/test.txt", res => { content.text = res == null ? "null" : res["aa"]; });
        });
    }
}
