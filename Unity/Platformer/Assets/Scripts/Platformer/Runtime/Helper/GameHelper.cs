using UnityEngine;

namespace Platformer
{
    public static class GameHelper
    {
        public static T Instantiate<T>(T original) where T : Object
        {
            var t = Object.Instantiate(original);
            var name = t.name;
            t.name = name.Substring(0, name.Length - 7);
            return t;
        }

        public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object
        {
            var t = Object.Instantiate(original, parent, worldPositionStays);
            var name = t.name;
            t.name = name.Substring(0, name.Length - 7);
            return t;
        }
    }
}