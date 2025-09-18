using Framework.Pool;
using UnityEngine;

namespace Examples
{
    public static class LayerUtility
    {
        public static void SetLayer(GameObject gameObject, int layer, bool includeChild = false)
        {
            if (includeChild)
            {
                var transforms = ListPool<Transform>.Get();
                gameObject.GetComponentsInChildren(true, transforms);
                var count = transforms.Count;
                for (var i = 0; i < count; i++)
                {
                    var transform = transforms[i];
                    transform.gameObject.layer = layer;
                }

                ListPool<Transform>.Release(transforms);
            }
            else
            {
                gameObject.layer = layer;
            }
        }

        public static int LayerToMask(int layer)
        {
            return 1 << layer;
        }
    }
}