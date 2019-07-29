using System.Collections.Generic;
using UnityEngine;

public class Test2Panel : Panel {
    protected override void OnInit() {
        base.OnInit();

//        Debug.Log("test2 init");
//        //RegisterEvent(UIType.Test1, (key, args) => { Debug.Log(key + "-" + args[0]); });
//
//        Debug.Log(Language.Get("key1"));
//        Debug.Log(Language.Get("ke2"));
//        Debug.Log(Language.Get("key3", 1));

        XButton button = transform.Find("Button").GetComponent<XButton>();
        button.onClick.AddListener(() => {Log.Debug("on click");});
        
        Log.Debug(args[0]);
        Log.Debug(args[1]);
        Log.Debug(args[2]);
    }

    public override void AcceptMessage(Dictionary<string, object> arg) {
        Log.Debug(arg["test"]);
    }

//
//    protected override void OnShow() {
//        Debug.Log("test2 show");
//    }
//
//    protected override void OnClose() {
//        base.OnClose();
//        
//        Debug.Log("test2 close");
//    }
}
