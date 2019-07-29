using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test1Panel : Panel {
    private XImage image;
    
    protected override void OnInit() {
        image = transform.Find("Image").GetComponent<XImage>();
//        image.LoadImage("Sprites/axe", img => {
//            img.SetNativeSize();
//        });

        image.UnloadImage();
    }
//
//    protected override void OnShow() {
//        base.OnShow();
//        
//        Debug.Log("test1 show");
//    }
//
//    protected override void OnClose() {
//        base.OnClose();
//        
//        Debug.Log("test1 close");
//    }
}
