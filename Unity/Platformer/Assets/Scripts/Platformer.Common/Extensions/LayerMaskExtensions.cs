using UnityEngine;

namespace Platformer.Common
{
    public static class LayerMaskExtensions
    {
        public static bool Contains(this LayerMask layerMask, int layer)
        {
            return (layerMask.value & (1 << layer)) > 0;
        }
    }
}