using Examples.Cursor;
using UnityEngine;

namespace Examples.TargetActor
{
    public class GameTargetAbilityCursor : ScriptableObject
    {
        public CursorType validCursor = CursorType.Attack;
        public CursorType invalidCursor = CursorType.AttackIllegal;

        public void ShowValidCursor()
        {
            GameCursor.Instance.SetCursorType(validCursor);
        }
        
        public void ShowInvalidCursor()
        {
            GameCursor.Instance.SetCursorType(invalidCursor);
        }

        public void Exit()
        {
            GameCursor.Instance.SetCursorType(CursorType.Default);
        }
    }
}