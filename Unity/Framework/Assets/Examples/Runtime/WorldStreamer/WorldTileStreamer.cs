using System;
using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    public class WorldTileStreamer
    {
        internal readonly WorldStreamer streamer;
        internal readonly WorldTileCollection collection;
        internal Vector3Int curPosition;
        internal Vector3Int minPosition;
        internal Vector3Int maxPosition;
        // internal int tileToLoadNum;
        // internal int tileLoadedNum;
        internal int loadingTileNum;
        internal int unloadingTileNum;
        internal bool forceUnloadNextFrame;

        private readonly Dictionary<Vector3Int, WorldTile> allTiles = new Dictionary<Vector3Int, WorldTile>();
        private readonly Dictionary<Vector3Int, WorldTileInstance> allTileInstance = new Dictionary<Vector3Int, WorldTileInstance>();
        internal readonly List<Vector3Int> waitToLoadTiles = new List<Vector3Int>();
        internal readonly List<UnloadTile> waitToUnloadTiles = new List<UnloadTile>();
        internal readonly List<WorldTileInstance> unloadedTilesThisFrame = new List<WorldTileInstance>();
        
        public WorldTileStreamer(WorldStreamer streamer, WorldTileCollection collection)
        {
            this.streamer = streamer;
            this.collection = collection;

            foreach (var worldTile in this.collection.worldTiles)
            {
                allTiles.Add(worldTile.position, worldTile);
            }
        }

        public void CheckPosition(Vector3 position)
        {
            var newPosition = collection.ToPositionInt(position);
            if (curPosition != newPosition)
            {
                forceUnloadNextFrame = Mathf.Abs(curPosition.x - newPosition.x) > collection.tileRange.x || Mathf.Abs(curPosition.y - newPosition.y) > collection.tileRange.y || Mathf.Abs(curPosition.z - newPosition.z) > collection.tileRange.z;
                curPosition = newPosition;
                OnPositionChange();
            }
        }

        private void OnPositionChange()
        {
            ProcessPosition();
            LoadTiles();
            UnloadTiles();
        }

        private void ProcessPosition()
        {
            minPosition.x = curPosition.x - collection.tileRange.x;
            minPosition.y = curPosition.y - collection.tileRange.y;
            minPosition.z = curPosition.z - collection.tileRange.z;

            maxPosition.x = curPosition.x + collection.tileRange.x;
            maxPosition.y = curPosition.y + collection.tileRange.y;
            maxPosition.z = curPosition.z + collection.tileRange.z;
        }
        
        private void LoadTiles()
        {
            for (var x = minPosition.x; x <= maxPosition.x; x++)
            {
                if (x < collection.minPosition.x || x > collection.maxPosition.x)
                {
                    continue;
                }
                
                for (var y = minPosition.y; y <= maxPosition.y; y++)
                {
                    if (y < collection.minPosition.y || y > collection.maxPosition.y)
                    {
                        continue;
                    }
                    
                    for (var z = minPosition.z; z <= maxPosition.z; z++)
                    {
                        if (z < collection.minPosition.z || z > collection.maxPosition.z)
                        {
                            continue;
                        }
                        
                        var position = new Vector3Int(x, y, z);
                        LoadTile(position);
                    }
                }
            }
        }

        private void LoadTile(Vector3Int position)
        {
            if (allTileInstance.TryGetValue(position, out var instance))
            {
                if (instance.state <= WorldTileState.Loaded)
                {
                    return;
                }

                if (instance.state == WorldTileState.WaitToUnload)
                {
                    //tileToLoadNum += 1;
                    waitToLoadTiles.Add(instance.worldTile.position);
                    waitToUnloadTiles.RemoveAll(tile => tile.position == position);
                }
            }
            else
            {
                if (!allTiles.TryGetValue(position, out var tile))
                {
                    return;
                }
                
                instance = new WorldTileInstance(this, tile);
                allTileInstance.Add(position, instance);
                
                //tileToLoadNum += 1;
                waitToLoadTiles.Add(position);
            }
        }

        public void Update()
        {
            var count = waitToLoadTiles.Count;
            if (count > 0)
            {
                count = Mathf.Min(count, streamer.maxParallelTileLoading - loadingTileNum);
                for (var i = count - 1; i >= 0; i--)
                {
                    var tile = waitToLoadTiles[i];
                    if (allTileInstance.TryGetValue(tile, out var instance))
                    {
                        instance.Load();
                    }

                    waitToLoadTiles.RemoveAt(i);
                }
            }
            
            unloadedTilesThisFrame.Clear();
            count = waitToUnloadTiles.Count;
            if (count > 0)
            {
                if (!forceUnloadNextFrame)
                {
                    count = Mathf.Min(count, streamer.maxParallelTileUnload - unloadingTileNum);
                }
                
                for (var i = count - 1; i >= 0; i--)
                {
                    var tile = waitToUnloadTiles[i];
                    if (forceUnloadNextFrame || tile.time + streamer.destroyTileDelay <= Time.time)
                    {
                        if (allTileInstance.TryGetValue(tile.position, out var instance))
                        {
                            instance.Unload();
                            unloadedTilesThisFrame.Add(instance);
                            allTileInstance.Remove(tile.position);
                        }
                        
                        waitToUnloadTiles.RemoveAt(i);
                    }
                }
            }

            forceUnloadNextFrame = false;
        }
        
        private void UnloadTiles()
        {
            foreach (var kv in allTileInstance)
            {
                if (kv.Value.state >= WorldTileState.WaitToUnload)
                {
                    continue;
                }
                
                var position = kv.Key;
                if (position.x < minPosition.x || position.x > maxPosition.x || position.y < minPosition.y || position.y > maxPosition.y || position.z < minPosition.z || position.z > maxPosition.z)
                {
                    // if (tileToLoadNum > 0)
                    // {
                    //     tileToLoadNum -= 1;
                    // }
                    
                    if (kv.Value.state == WorldTileState.Loading)
                    {
                        loadingTileNum -= 1;
                    }
                    
                    kv.Value.WaitToUnload();
                    waitToLoadTiles.Remove(position);
                    waitToUnloadTiles.Add(new UnloadTile(position, Time.time));
                }
            }
        }

        internal void OnTileLoadStart(WorldTileInstance tile)
        {
            loadingTileNum += 1;
        }
        
        internal void OnTileLoadComplete(WorldTileInstance tile)
        {
            loadingTileNum -= 1;
            // tileLoadedNum += 1;
            // if (tileLoadedNum >= tileToLoadNum)
            // {
            //     tileToLoadNum = 0;
            //     tileLoadedNum = 0;
            // }
        }
        
        internal void OnTileUnloadStart(WorldTileInstance tile)
        {
            unloadingTileNum += 1;
        }
        
        internal void OnTileUnloadComplete(WorldTileInstance tile)
        {
            unloadingTileNum -= 1;
        }
        
        internal readonly struct UnloadTile : IEquatable<UnloadTile>
        {
            public readonly Vector3Int position;
            public readonly float time;
            
            public UnloadTile(Vector3Int position, float time)
            {
                this.position = position;
                this.time = time;
            }

            public bool Equals(UnloadTile other)
            {
                return position.Equals(other.position) && time.Equals(other.time);
            }

            public override bool Equals(object obj)
            {
                return obj is UnloadTile other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(position, time);
            }
        }
    }
}