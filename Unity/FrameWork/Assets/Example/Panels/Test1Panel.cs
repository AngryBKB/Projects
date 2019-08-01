using UnityEngine;

public class Test1Panel : Panel {
    private XImage image;
    
    protected override void OnInit() {
        image = transform.Find("Image").GetComponent<XImage>();
        image.LoadImage("Sprites/axe", img => {
            img.SetNativeSize();
            img.color = Color.clear;
        });
    }
}
