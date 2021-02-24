using UnityEngine;

#if UNITY_EDITOR
namespace Examples {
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
    }
}
#endif