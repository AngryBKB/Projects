using UnityEngine;

public class Test2Panel : Panel {
    protected override void OnInit() {
        base.OnInit();

        Debug.Log("test2 init");
        RegisterEvent(UIType.Test1, (key, args) => { Debug.Log(key + "-" + args[0]); });

        Debug.Log(Language.Get("key1"));
        Debug.Log(Language.Get("ke2"));
        Debug.Log(Language.Get("key3", 1));
        Debug.Log(Language.Get("fji"));
        Debug.Log(Language.Get("key4", 34, 12));
        Debug.Log(Language.Get("key4", 12));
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
