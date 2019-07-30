using System.Collections.Generic;
using UnityEngine;

public class Test2Panel : Panel {
    protected override void OnInit() {
        base.OnInit();
        XButton button = transform.Find("Button").GetComponent<XButton>();
        button.onClick.AddListener(() => {Log.Debug("on click");});
    }

    public override void AcceptMessage(Dictionary<string, object> arg) {
        Log.Debug(arg["test"]);
    }
}
