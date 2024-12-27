using UnityEngine;

namespace Examples
{
    public static class LayerUtility
    {
        public static void SetLayer(GameObject gameObject, int layer, bool includeChild = false)
        {
            gameObject.layer = layer;

            if (includeChild)
            {
                var transform = gameObject.transform;
                var count = transform.childCount;
                for (var i = 0; i < count; i++)
                {
                    var child = transform.GetChild(i);
                    SetLayer(child.gameObject, layer, true);
                }
            }
        }

        public static int LayerToMask(int layer)
        {
            return 1 << layer;
        }
    }
}