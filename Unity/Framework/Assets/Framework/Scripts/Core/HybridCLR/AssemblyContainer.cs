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

    // [Serializable]
    // public struct AssemblyHotDefinition
    // {
    //     public TextAsset asset;
    //     public AssemblyHotPolicy policy;
    // }
    //
    // public enum AssemblyHotPolicy
    // {
    //     Application,
    //     Hot,
    // }
}