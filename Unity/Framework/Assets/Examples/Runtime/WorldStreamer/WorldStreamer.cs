using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    public delegate void WorldTileUnloadedDelegate(WorldTileInstance tile);
    
    public class WorldStreamer : MonoBehaviour
    {
        [SerializeField]
        private Transform positionTarget;
        
        [SerializeField]
        private float positionCheckInterval = 0.2f;

        [SerializeField]
        public float destroyTileDelay = 1f;

        [SerializeField]
        public int maxParallelTileLoading = 2;

        [SerializeField]
        public int maxParallelTileUnload = 1;
        
        [SerializeField]
        private List<WorldTileCollection> tileCollections = new List<WorldTileCollection>();

        private readonly Dictionary<Vector3Int, WorldTileUnloadedDelegate> onWorldTileUnloadedEvents = new Dictionary<Vector3Int, WorldTileUnloadedDelegate>();
        private readonly List<WorldTileStreamer> tileStreamers = new List<WorldTileStreamer>();
        private float positionCheckTimer;

        public int waitToLoadNum
        {
            get
            {
                var count = 0;
                foreach (var tileStreamer in tileStreamers)
                {
                    count += tileStreamer.waitToLoadTiles.Count;
                }
                
                return count;
            }
        }
        
        public int waitToUnloadNum
        {
            get
            {
                var count = 0;
                foreach (var tileStreamer in tileStreamers)
                {
                    count += tileStreamer.waitToUnloadTiles.Count;
                }
                
                return count;
            }
        }
        
        public int loadingTileNum
        {
            get
            {
                var count = 0;
                foreach (var tileStreamer in tileStreamers)
                {
                    count += tileStreamer.loadingTileNum;
                }
                
                return count;
            }
        }
        
        public int unloadingTileNum
        {
            get
            {
                var count = 0;
                foreach (var tileStreamer in tileStreamers)
                {
                    count += tileStreamer.unloadingTileNum;
                }
                
                return count;
            }
        }

        private void Awake()
        {
            foreach (var collection in tileCollections)
            {
                var streamer = new WorldTileStreamer(this, collection);
                tileStreamers.Add(streamer);
            }
        }

        private void Update()
        {
            positionCheckTimer += Time.deltaTime;
            if (positionCheckTimer >= positionCheckInterval)
            {
                positionCheckTimer -= positionCheckInterval;
                CheckPositionInternal();
            }

            var isUnloadedThisFrame = false;
            foreach (var streamer in tileStreamers)
            {
                streamer.Update();
                isUnloadedThisFrame |= streamer.unloadedTilesThisFrame.Count > 0;
            }

            if (isUnloadedThisFrame)
            {
                Resources.UnloadUnusedAssets();
            }

            if (ExampleInput.LeftMousePressed)
            {
                var x = Random.Range(-1000f, 1000f);
                var z = Random.Range(-1000f, 1000f);
                positionTarget.position = new Vector3(x, 0, z);
            }

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        public void CheckPosition()
        {
            CheckPositionInternal();
        }

        private void CheckPositionInternal()
        {
            var position = positionTarget.position;
            foreach (var streamer in tileStreamers)
            {
                streamer.CheckPosition(position);
            }
        }

        public void SetPositionTarget(Transform target)
        {
            positionTarget = target;
            CheckPositionInternal();
        }
        
        public void RegisterWorldTileUnloadedEvent(Vector3Int position, WorldTileUnloadedDelegate onWorldTileUnloaded)
        {
            if (onWorldTileUnloadedEvents.TryGetValue(position, out var worldTileUnloadedEvents))
            {
                worldTileUnloadedEvents += onWorldTileUnloaded;
                onWorldTileUnloadedEvents[position] = worldTileUnloadedEvents;
            }
            else
            {
                worldTileUnloadedEvents = onWorldTileUnloaded;
                onWorldTileUnloadedEvents.Add(position, worldTileUnloadedEvents);
            }
        }

        public void UnregisterWorldTileUnloadedEvent(Vector3Int position, WorldTileUnloadedDelegate onWorldTileUnloaded)
        {
            if (onWorldTileUnloadedEvents.TryGetValue(position, out var worldTileUnloadedEvents))
            {
                worldTileUnloadedEvents -= onWorldTileUnloaded;
                if (worldTileUnloadedEvents == null)
                {
                    onWorldTileUnloadedEvents.Remove(position);
                }
                else
                {
                    onWorldTileUnloadedEvents[position] = worldTileUnloadedEvents;
                }
            }
        }

        internal void OnTileLoadComplete(WorldTileStreamer streamer, WorldTileInstance tile)
        {
            DispatchWorldTileUnloadedEvent(tile);
        }
        
        private void DispatchWorldTileUnloadedEvent(WorldTileInstance tile)
        {
            if (onWorldTileUnloadedEvents.TryGetValue(tile.worldTile.position, out var worldTileDestroyedEvents))
            {
                worldTileDestroyedEvents(tile);
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            DrawGizmos();
        }

        private void OnDrawGizmosSelected()
        {
            DrawGizmos();
        }

        private void DrawGizmos()
        {
            foreach (var collection in tileCollections)
            {
                if (collection != null)
                {
                    collection.DrawGizmo();
                }
            }
        }
#endif
    }
}