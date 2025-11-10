using System;
using System.Collections;
using Framework.Logger;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Examples
{
    public class WorldTileInstance
    {
        public readonly WorldTileStreamer streamer;
        public readonly WorldTile worldTile;
        
        public WorldTileState state;
        internal GameObject root;
        public bool isAssetLoaded;

        private string name;
        private Coroutine coroutine;
        public event Action<WorldTileInstance> onLoadComplete;
        public event Action<WorldTileInstance> onUnloadComplete;
        
        public WorldTileInstance(WorldTileStreamer streamer, WorldTile worldTile)
        {
            this.streamer = streamer;
            this.worldTile = worldTile;
            state = WorldTileState.None;
        }
        
        public void Load()
        {
            if (!isAssetLoaded)
            {
                state = WorldTileState.Loading;
                OnLoadStart();

                var worldStreamer = Object.FindObjectOfType<WorldStreamer>();
                coroutine = worldStreamer.StartCoroutine(LoadCoroutine());
            }
            else
            {
                root.name = name;
                state = WorldTileState.Loaded;
            }
        }

        private IEnumerator LoadCoroutine()
        {
            yield return new WaitForSeconds(Random.Range(0.2f, 0.5f));
            
            var collection = streamer.collection;
            GameObject prefab = null;
            #if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(collection.GetAssetPath(worldTile.asset));
            #endif
            
            name = prefab.name;
            root = Object.Instantiate(prefab);
            root.transform.position = collection.ToPositionWorld(worldTile.position);
            isAssetLoaded = true;
            
            state = WorldTileState.Loaded;
            coroutine = null;
            
            OnLoadComplete();
        }

        private void OnLoadStart()
        {
            streamer.OnTileLoadStart(this);
        }
        
        private void OnLoadComplete()
        {
            streamer.OnTileLoadComplete(this);
            if (onLoadComplete != null)
            {
                onLoadComplete.Invoke(this);
            }
        }

        public void WaitToUnload()
        {
            StopLoading();
                
            state = WorldTileState.WaitToUnload;

            if (isAssetLoaded)
            {
                root.name = string.Format("{0}({1})", name, WorldTileState.WaitToUnload);
            }
        }

        private void StopLoading()
        {
            if (state == WorldTileState.Loading && coroutine != null)
            {
                var worldStreamer = Object.FindObjectOfType<WorldStreamer>();
                worldStreamer.StopCoroutine(coroutine);
                coroutine = null;
                
                Log.DebugFormat("tile stop loading:{0}", worldTile.position);
            }
        }
        
        public void Unload()
        {
            OnUnloadStart();
            if (isAssetLoaded)
            {
                Object.Destroy(root);
                isAssetLoaded = false;
                root = null;
            }
            
            OnUnloadComplete();
            state = WorldTileState.Unloaded;
        }
        
        public void OnUnloadStart()
        {
            streamer.OnTileUnloadStart(this);
        }

        private void OnUnloadComplete()
        {
            streamer.OnTileUnloadComplete(this);
            if (onUnloadComplete != null)
            {
                onUnloadComplete.Invoke(this);
            }
        }

        public GameObject GetRoot()
        {
            return root;
        }
    }

    public enum WorldTileState
    {
        None,
        Loading,
        Loaded,
        WaitToUnload,
        Unloaded
    }
}