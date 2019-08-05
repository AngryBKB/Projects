using System.Collections.Generic;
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
        
        var value = new Dictionary<string, string>() {
            ["aa"] = "abc",
            ["feiw"] = "",
            ["abc"] = "er",
        };
        
        saveBtn.onClick.AddListener(() => {
            FileManager.Instance.Save("aa/test.txt", value, res => content.text = res.ToString());
        });
        
        loadBtn.onClick.AddListener(() => {
            FileManager.Instance.Load("aa/test.txt", res => {
                content.text = res == null ? "null" : res["feiw"];
            });
        });
    }
}
