using System.Collections.Generic;
using Framework.Core;
using Framework.Logger;
using UnityEngine;

namespace Examples.Cursor
{
    public class GameCursor : Singleton<GameCursor>
    {
        private CursorType cursorType;
        private readonly Dictionary<CursorType, CursorData> cursorDatas = new Dictionary<CursorType, CursorData>();

        public void Init(CursorDatas datas)
        {
            foreach (var data in datas.cursorDatas)
            {
                cursorDatas.Add(data.cursorType, data);
            }
        }
        
        public void SetCursorType(CursorType type, bool force = false)
        {
            if (force || cursorType != type)
            {
                if (cursorDatas.TryGetValue(type, out var cursorData))
                {
                    UnityEngine.Cursor.SetCursor(cursorData.texture, Vector2.zero, CursorMode.Auto);
                }
                else
                {
                    //Log.ErrorFormat("not exist cursor data for {0}", type);
                }
            }
        }
    }
}