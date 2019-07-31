using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using System.Text;

public class Test1Panel : Panel {
    private XImage image;
    
    protected override void OnInit() {
        image = transform.Find("Image").GetComponent<XImage>();
        image.LoadImage("Sprites/axe", img => {
            img.SetNativeSize();
            image.UnloadImage();
        });

        string s = "abc中文12,.'";

        File.WriteAllBytes(Application.persistentDataPath + "/test.txt", Encoding.UTF8.GetBytes(s));
    }
}
