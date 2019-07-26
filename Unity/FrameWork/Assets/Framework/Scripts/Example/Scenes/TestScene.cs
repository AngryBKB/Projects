using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor.Sprites;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public enum UIType {
    Test1,
    Test2,
    QuitApp
}

public class TestClass {
    
}

public class TestScene : Scene {
    private readonly List<GO_Reusable> _gos = new List<GO_Reusable>();
    public override void Enter() {
        Debug.Log("enter scene");
        EventManager.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        AudioManager.Instance.PlayEffect("Audios/Remote");
        AudioManager.Instance.PlayEffect("Audios/Remote");
        AudioManager.Instance.PlayEffect("Audios/Remote");

//        AudioManager.Instance.PlayEffect("Remote");
//        AudioManager.Instance.PlayBGM("City_Spring_BG");
//        AudioManager.Instance.EffectVolume = 0.2f;
//
        UIManager.Instance.OpenUI(UIType.Test1);
        UIManager.Instance.OpenUI(UIType.Test2);
        Debug.Log(Language.Get("key1"));

        EventManager.RegisterEvent(EventType.OnEscape, OnEscape);
        ResourcesManager.LoadAssetAsync<GameObject>("aa/aa", o => { Debug.Log("aa = null " + (o == null).ToString()); });
    }

    private void OnEscape(object[] args) {
        Debug.Log("escape");
        UIManager.Instance.OpenUI(UIType.QuitApp);
    }

    private void OnPanelOpened(object[] args) {
        Debug.Log(args[0] + " open");
    }

    private void OnPanelClosed(object[] args) {
        Debug.Log(args[0] + " close");
    }

    private GameObject goo;
    public override void Update() {
        if (Input.GetKeyDown(KeyCode.H)) {
            UIManager.Instance.HideUI(UIType.Test2);
        }

        if (Input.GetKeyDown(KeyCode.S)) {
            UIManager.Instance.ShowUI(UIType.Test2);
        }

        if (Input.GetKeyDown(KeyCode.J)) {
            GO_Reusable go = PoolManager.Instance.GetObject<GO_Reusable>("Prefabs/Reusables/GO", 99);
            _gos.Add(go);
        }

        if (Input.GetKeyDown(KeyCode.K)) {
            if (_gos.Count == 0) return;
            int i = Random.Range(0, _gos.Count);
            GO_Reusable go = _gos[i];
            _gos.RemoveAt(i);
            PoolManager.Instance.ReleaseObject(go);
        }

        if (Input.GetKeyDown(KeyCode.I)) {
            if (_gos.Count == 0) return;
            PoolManager.Instance.ReleaseAllObject("Prefabs/Reusables/GO");
            _gos.Clear();
        }

        if (Input.GetKeyDown(KeyCode.O)) {
            PoolManager.Instance.ReleaseAllObject();
        }

        if (Input.GetKeyDown(KeyCode.P)) {
            PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/GO");
        }

        if (Input.GetKeyDown(KeyCode.T)) {
            PoolManager.Instance.GetObject<GO_Reusable>("Prefabs/Reusables/GO2", 98);
        }
        if (Input.GetKeyDown(KeyCode.U)) {
            PoolManager.Instance.ClearObjectPool("Prefabs/Reusables/GO2");
        }

        if (Input.GetKeyDown(KeyCode.R)) {
            UIManager.Instance.OpenUI(UIType.Test2);
        }

        if (Input.GetKeyDown(KeyCode.S)) {
            AudioManager.Instance.PlayEffect("Audios/Fire");
        }

        if (Input.GetKeyDown(KeyCode.H)) {
            ResourcesManager.LoadAssetAsync<GameObject>("Prefabs/Reusables/GO", o => {
                Debug.Log("GO: " + (o == null).ToString());
                goo = (GameObject) o;
                Debug.Log("mat id: " + goo.GetComponent<Renderer>().sharedMaterial.GetInstanceID()
                                     + "   img id: " +
                                     goo.GetComponent<Renderer>().sharedMaterial.mainTexture.GetInstanceID());
            }, f => {
                Debug.Log("go f: " + f);
            });
            
            ResourcesManager.LoadAssetAsync<GameObject>("Prefabs/Reusables/GO2", o => {
                Debug.Log("GO2: " + (o == null).ToString());
            }, f => {
                Debug.Log("go2 f: " + f);
            });
            
            ResourcesManager.LoadAssetAsync<Material>("Materials/GO_Mat", o => {
                Debug.Log((o == null).ToString() + "   mat id: " + o.GetInstanceID() + "   img id: " + ((Material)o).mainTexture.GetInstanceID());
            }, f => {
                Debug.Log("mat f: " + f);
            });
        }

        if (Input.GetKeyDown(KeyCode.G)) {
            ResourcesManager.LoadAssetAsync<Material>("Materials/GO_Mat", o => {
                Debug.Log((o == null).ToString() + "   mat id: " + o.GetInstanceID() + "   img id: " + ((Material)o).mainTexture.GetInstanceID());
            });
        }

        if (Input.GetKeyDown(KeyCode.L)) {
            ResourcesManager.LoadAssetAsync<TextAsset>("Languages/Language", Debug.Log);
        }

        if (Input.GetKeyDown(KeyCode.X)) {
            ResourcesManager.LoadAssetAsync<Sprite>("Sprites/apple", obj => {
                Debug.Log(obj);
                Debug.Log((Sprite) obj);
            });
        }

        if (Input.GetKeyDown(KeyCode.V)) {
            AssetBundle assetBundle = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/AssetBundles/" + "sprites/apple");
            Texture apple = (Texture)assetBundle.LoadAsset("apple", typeof(Texture));
            Debug.Log(apple.GetInstanceID());
            
            Sprite apple2 = (Sprite)assetBundle.LoadAsset("apple", typeof(Sprite));
            Debug.Log(apple2.GetInstanceID());
            
            Texture apple3 = (Texture)assetBundle.LoadAsset("apple", typeof(Texture));
            Debug.Log(apple3.GetInstanceID());
            
            Sprite apple4 = (Sprite)assetBundle.LoadAsset("apple", typeof(Sprite));
            Debug.Log(apple4.GetInstanceID());
        }
    }

    public override void Leave() {
        EventManager.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.UnregisterEvent(EventType.OnEscape, OnEscape);
        Debug.Log("leave scene");
    }
}