using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using UnityEngine.Windows;

public class Test1Panel : Panel {
    private XText content;
    private XButton saveBtn;
    private XButton loadBtn;

    protected override void OnInit() {
        content = transform.Find("Text").GetComponent<XText>();
        saveBtn = transform.Find("Save").GetComponent<XButton>();
        loadBtn = transform.Find("Load").GetComponent<XButton>();
        
        object value = new TestClass() { a = 1, b = true, s = "str" };
        saveBtn.onClick.AddListener(() => {
            FileManager.Instance.SaveAsync("aa/test.txt", value, res => content.text = res.ToString());
        });
        
        loadBtn.onClick.AddListener(() => {
            FileManager.Instance.LoadAsync("aa/test.txt", obj => {
                //content.text = !(obj is TestClass dic) ? "null" : dic["fe"];
                var tc = obj as TestClass;
                Log.Debug(tc.a + "--" + tc.b + "--" + tc.s);
            });
        });
    }
}
