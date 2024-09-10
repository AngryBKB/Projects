using System;
using UnityEngine;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/Assets/Custom/Pack Method", fileName = nameof(CustomPackMethod), order = 4)]
    public class CustomPackMethod : ScriptableObject
    {
        public virtual string Pack(BuildContext context, string assetPath, string entryPath)
        {
            throw new NotImplementedException();
        }
    }
}