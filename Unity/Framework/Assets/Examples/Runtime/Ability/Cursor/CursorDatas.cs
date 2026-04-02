using System;
using System.Collections.Generic;
using UnityEngine;

namespace Examples.Cursor
{
    [CreateAssetMenu(menuName = "RPGSystem/CursorDatas", fileName = nameof(CursorDatas))]
    public class CursorDatas : ScriptableObject
    {
        public List<CursorData> cursorDatas = new List<CursorData>();
    }
    
    [Serializable]
    public class CursorData
    {
        public CursorType cursorType;
        public Texture2D texture;
        public Vector2 hotspot = Vector2.zero;
    }
}