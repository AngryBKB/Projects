using System.Collections.Generic;
using UnityEngine;

public static class Extension
{
    public static bool Contains(this LayerMask layerMask, int layer)
    {
        return (layerMask.value & 1 << layer) > 0;
    }

    public static void GetBits(this LayerMask layerMask, ref List<int> list)
    {
        for (var i = 0; i < 32; i++)
        {
            if ((layerMask.value & 1 << i) > 0)
            {
                list.Add(i);
            }
        }
    }
}