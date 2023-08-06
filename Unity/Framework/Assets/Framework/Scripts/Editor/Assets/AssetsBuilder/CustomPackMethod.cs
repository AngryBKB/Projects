using System;
using UnityEngine;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Assets/Custom/Pack Method", fileName = nameof(AssetGroup), order = 3)]
    public class CustomPackMethod : ScriptableObject
    {
        public virtual string Pack(BuildContext context, string assetPath, string entryPath)
        {
            throw new NotImplementedException();
        }
    }
}