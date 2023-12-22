using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    [CreateAssetMenu(menuName = "Framework/Assets/Assembly/Container", fileName = nameof(AssemblyContainer), order = 5)]
    public class AssemblyContainer : ScriptableObject
    {
        public List<TextAsset> aotAssemblies = new List<TextAsset>();
        public List<TextAsset> hotAssemblies = new List<TextAsset>();
    }
}