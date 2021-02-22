using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Animations;

namespace Framework.Core {
    public partial class Asset : RefCounter, IEnumerator {

        protected bool m_IsDone;

        public virtual bool isDone => m_IsDone;
        
        public string name { get; protected set; }

        public Object asset { get; protected set; }
        
        public readonly Dictionary<string, Object> subAssets = new Dictionary<string, Object>();

        public Asset(Object[] assets) {
            asset = assets[0];
            for (var i = 1; i < assets.Length; i++) {
                subAssets.Add(assets[i].name, assets[i]);
            }
        }

        public virtual Object GetAsset(string assetName, bool main = true) {
            if (string.IsNullOrEmpty(assetName)) {
                return null;
            }
            
            var temp = asset;
            if (!main) {
                subAssets.TryGetValue(assetName, out temp);
            }
            
            return temp;
        }

        public virtual Object[] GetAssets() {
            var assets = new Object[1 + subAssets.Count];

            int index = 0;
            assets[index++] = asset;
            
            foreach (var subAsset in subAssets.Values) {
                assets[index++] = subAsset;
            }

            return assets;
        }

        public virtual bool Update() {
            return false;
        }

        public bool MoveNext() {
            return !isDone;
        }

        public void Reset() {
            
        }

        public object Current => null;
    }

    public partial class Asset {
        public TextAsset textAsset {
            get {
                return asset as TextAsset;
            }
        }

        public Font font {
            get {
                return asset as Font;
            }
        }

        public Material material {
            get {
                return asset as Material;
            }
        }

        public Texture texture {
            get {
                return asset as Texture;
            }
        }

        public Sprite sprite {
            get {
                return asset as Sprite;
            }
        }

        public GameObject prefab {
            get {
                return asset as GameObject;
            }
        }

        public AudioClip audioClip {
            get {
                return asset as AudioClip;
            }
        }

        public AnimationClip animationClip {
            get {
                return asset as AnimationClip;
            }
        }

        public AnimatorController animatorController {
            get {
                return asset as AnimatorController;
            }
        }

        public Sprite GetSprite(string spriteName) {
            return GetAsset(spriteName, false) as Sprite;
        }
    }
}