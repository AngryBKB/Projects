using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Object = System.Object;

namespace FrameWork { 
    public class AtlasManager : Singleton<AtlasManager> {
        private readonly Dictionary<string, Atlas> atlases = new Dictionary<string, Atlas>();
        private readonly Dictionary<string, Atlas> maps = new Dictionary<string, Atlas>();
        
        public UnityEngine.Sprite LoadSprite(string spritePath) {
            int index = spritePath.LastIndexOf('/');
            string atlasPath = spritePath.Substring(0, index);
            string spriteName = spritePath.Substring(index + 1);

            return LoadSprite(atlasPath, spriteName);
        }

        private AtlasManager() {
            
        }

        public UnityEngine.Sprite LoadSprite(string atlasPath, string spriteName) {
            if (!atlases.TryGetValue(atlasPath, out var atlas)) {
                atlas = LoadAtlas(atlasPath);
                atlas.onZeroRef = OnAtlasZeroRef;
                atlases[atlasPath] = atlas;
            }

            var sprite = atlas.LoadSprite(spriteName);
            if (sprite != null) {
                maps[sprite.name] = atlas;
            }
            
            return sprite;
        }

        public void LoadSprite(string atlasPath, string spriteName, Action<UnityEngine.Sprite> onLoadSprite) {
            if (atlases.TryGetValue(atlasPath, out var atlas)) {
                var sprite = atlas.LoadSprite(spriteName);
                if (sprite != null) {
                    maps[sprite.name] = atlas;
                }
                onLoadSprite(sprite);
            }
            else {
                LoadAtlasAsync(atlasPath, _atlas => {
                    _atlas.onZeroRef = OnAtlasZeroRef;
                    atlases[atlasPath] = _atlas;
                    var sprite = _atlas.LoadSprite(spriteName);
                    if (sprite != null) {
                        maps[sprite.name] = _atlas;
                    }
                    
                    onLoadSprite(sprite);
                });
            }
        }

        private static Atlas LoadAtlas(string path) {
            var objects = Resources.LoadAll(path);
      
            var atlas = new Atlas();
            atlas.Init(path, objects[0] as Texture2D, objects);

            return atlas;
        }

        private static void LoadAtlasAsync(string path, Action<Atlas> onAtlasLoaded) {
            var atlas = LoadAtlas(path);
            atlas.onZeroRef = onAtlasLoaded;
            onAtlasLoaded(atlas);
        }

        public void UnloadSprite(UnityEngine.Sprite sprite) {
            string name = sprite.name;
            if (maps.TryGetValue(name, out var atlas)) {
                if (atlas.UnloadSprite(sprite)) {
                    maps.Remove(name);
                }
            }
        }

        private void OnAtlasZeroRef(Atlas atlas) {
            Resources.UnloadAsset(atlas.texture2D);
            atlases.Remove(atlas.path);
        }

        private class Atlas {
            public int refCount { get; private set; }
            public string path { get; private set; }
            public Texture2D texture2D { get; private set; }
            public readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

            public Action<Atlas> onZeroRef;

            public void Init(string path, Texture2D texture2D, Object[] objects) {
                this.path = path;
                this.texture2D = texture2D;
                foreach (Object obj in objects) {
                    var sprite = obj as UnityEngine.Sprite;
                    if (sprite != null) {
                        sprites[sprite.name] = new Sprite(sprite);
                    }
                }

                refCount = 0;
            }

            public UnityEngine.Sprite LoadSprite(string name) {
                if (sprites.TryGetValue(name, out var sprite)) {
                    sprite.refCount++;
                    refCount++;
                    
                    return sprite.sprite;
                }

                if (refCount == 0) {
                    OnZeroRef();
                }

                return null;
            }

            public bool UnloadSprite(UnityEngine.Sprite sprite) {
                if (sprites.TryGetValue(sprite.name, out var _sprite)) {
                    _sprite.refCount--;
                    refCount--;
                    if (refCount == 0) {
                        OnZeroRef();
                    }
                    
                    return _sprite.refCount == 0;
                }

                return false;
            }

            protected void OnZeroRef() {
                onZeroRef?.Invoke(this);
            }

            public void Dispose() {
                path = "";
                sprites.Clear();
            }
        }
        
        private class Sprite {
            public int refCount { get; set; }
            public UnityEngine.Sprite sprite { get; private set; }
            public string name => sprite != null ? sprite.name : "";

            public Sprite(UnityEngine.Sprite sprite) {
                this.sprite = sprite;
            }

            private void Dispose() {
                sprite = null;
            }
        }
    }   
}