using System;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Examples
{
    public class WorldTileCollection : ScriptableObject
    {
        public string tileName;
        public string tilePath;
        public Vector3Int splitSize = new Vector3Int(256, 0, 256);
        public Vector3Int tileRange = new Vector3Int(3, 0, 3);
        public List<WorldTile> worldTiles = new List<WorldTile>();
        public Vector3Int minPosition;
        public Vector3Int maxPosition;

#if UNITY_EDITOR
        public List<string> splitGameObjectParents = new List<string>();
        public List<string> splitGameObjects = new List<string>();

        public bool drawGizmo;
        public Color gizmoColor = Color.white;
        public Vector3Int gizmoSize = new Vector3Int(5, 0, 5);
        public Vector3 gizmoOffset = Vector3.zero;
#endif
        
        public Vector3Int ToPositionInt(Vector3 worldPosition)
        {
            var x = FloorToInt(worldPosition.x, splitSize.x);
            var y = FloorToInt(worldPosition.y, splitSize.y);
            var z = FloorToInt(worldPosition.z, splitSize.z);
            return new Vector3Int(x, y, z);
        }

        public Vector3 ToPositionWorld(Vector3Int positionInt)
        {
            return (Vector3)(splitSize * positionInt) + GetSplitHalfSize();
        }

        public string GetAssetPath(string asset)
        {
            return Path.Combine(tilePath, asset);
        }

        public Vector3 GetSplitHalfSize()
        {
            return (Vector3)splitSize * 0.5f;
        }
        
        public static int CeilToInt(float x, float y)
        {
            if (y <= 0)
            {
                return 0;
            }
            
            var div = x / y;
            var round = Mathf.RoundToInt(div);
            if (Mathf.Abs(div - round) <= 0.0001f)
            {
                return round;
            }
            
            return Mathf.CeilToInt(div);
        }

        public static int FloorToInt(float x, float y)
        {
            if (y <= 0)
            {
                return 0;
            }

            var div = x / y;
            var round = Mathf.RoundToInt(div);
            if (Mathf.Abs(div - round) <= 0.0001f)
            {
                return round;
            }
            
            return Mathf.FloorToInt(div);
        }

        public void DrawGizmo()
        {
            if (!drawGizmo)
            {
                return;
            }
                
            Handles.color = gizmoColor;
            var x = gizmoSize.x;
            var y = gizmoSize.y;
            var z = gizmoSize.z;

            for (var i = -x; i <= x; i++)
            {
                for (var j = -y; j <= y; j++)
                {
                    for (var k = -z; k <= z; k++)
                    {
                        var worldPosition = ToPositionWorld(new Vector3Int(i, j, k)) + gizmoOffset;
                        Handles.DrawWireCube(worldPosition, splitSize);
                    }
                }
            }
        }
    }

    [Serializable]
    public class WorldTile
    {
        public Vector3Int position;
        public string asset;
    }
}