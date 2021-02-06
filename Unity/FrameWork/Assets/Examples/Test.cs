using System;
using Framework.Core;
using UnityEngine;

#if UNITY_EDITOR
public class Test : MonoBehaviour {
    private void Start() {
        // var assetBundle = AssetBundle.LoadFromFile(PathUtility.EditorBuildAssetBundlePath + "/sprites/login.unity3d");
        // var request = assetBundle.LoadAssetWithSubAssetsAsync("login");
        //
        // request.completed += _ => {
        //     var objs = request.allAssets;
        //     foreach (var obj in objs) {
        //         Debug.Log(obj.name);
        //     }
        // };

    }

    private void OnDestroy() {
        AssetBundle.UnloadAllAssetBundles(true);
    }

    private void OnTriggerEnter(Collider other) {
        Log.Error(Game.Instance.frame);
    }
}
#endif