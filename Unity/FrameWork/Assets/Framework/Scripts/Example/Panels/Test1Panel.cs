using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

public class Test1Panel : Panel {
    private XImage image;
    
    protected override void OnInit() {
        image = transform.Find("Image").GetComponent<XImage>();
        image.LoadImage("Sprites/axe", img => {
            img.SetNativeSize();
            image.UnloadImage();
        });

        StartCoroutine(Test());
    }
    
    private IEnumerator Test() {
        var request = UnityWebRequest.Get(@"file:///F:/Test/fire");
        request.downloadHandler = new DownloadHandlerAssetBundle(request.url, 1071400608);
        yield return request.SendWebRequest();
        if (request.isHttpError||request.isNetworkError)
            Log.Debug(request.error);


        var bundle = DownloadHandlerAssetBundle.GetContent(request);
        var clip = bundle.LoadAsset<AudioClip>("Fire");
        AudioManager.Instance.PlayEffect(clip);
        yield return null;
    }
}
