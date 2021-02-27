using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Framework.Core {
    public partial class Asset : RefCounter, IEnumerator {
        public string name { get; }

        public bool isDone { get; protected set; }
        
        public bool isError { get; protected set; }

        public Object asset { get; protected set; }
        
        public readonly Dictionary<string, Object> subAssets = new Dictionary<string, Object>();
        
        private Callback<Asset> onComplete;

        public event Callback<Asset> OnComplete {
            add {
                if (isDone) {
                    value.SInvoke(this);
                }
                else {
                    onComplete += value;
                }
            }
            remove {
                onComplete -= value;
            }
        }

        internal Asset(string name) {
            this.name = name;
        }

        internal virtual bool Update() {
            return false;
        }
        
        protected void OnAssetsLoaded(Object[] assets = null) {
            if (assets != null && assets.Length > 0) {
                asset = assets[0];
                for (var i = 1; i < assets.Length; i++) {
                    subAssets.Add(assets[i].name, assets[i]);
                } 
            }
            else {
                isError = true;
            }
            
            isDone = true;
            onComplete.SInvoke(this);
            onComplete = null;
        }
        
        public override void Dispose() {
            onComplete = null;
            base.Dispose();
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

        public Texture2D texture2D {
            get {
                return asset as Texture2D;
            }
        }
        
        public Texture3D texture3D {
            get {
                return asset as Texture3D;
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

        public Sprite GetSprite(string spriteName) {
            if (string.IsNullOrEmpty(spriteName)) {
                return null;
            }
            
            subAssets.TryGetValue(spriteName, out var obj);
            return obj as Sprite;
        }
    }
}