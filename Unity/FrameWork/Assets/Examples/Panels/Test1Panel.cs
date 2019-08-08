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

        var t = ResourcesManager.LoadAsset<TextAsset>("Texts/TestTexts");
        Log.Debug(t.text);

        TestClass value = new TestClass() { a = 1, b = true, s = "a" };

        StringBuilder stringBuilder = new StringBuilder();
        for (int i = 0; i < 5000; i++) {
            stringBuilder.Append(t.text);
        }

        value.s = stringBuilder.ToString();
        saveBtn.onClick.AddListener(() => {
            FileManager.Instance.SaveAsync("aa/test.txt", value, res => content.text = res.ToString());
        });
        
        loadBtn.onClick.AddListener(() => {
            FileManager.Instance.LoadAsync("aa/test.txt", obj => {
                //content.text = !(obj is TestClass dic) ? "null" : dic["fe"];
                var tc = obj as TestClass;
                //Log.Debug(tc.a + "--" + tc.b + "--" + tc.s);
            });
        });
    }
    
    private int i = 0;
    private void Update(){
        content.text = (i++).ToString();
    }
}
