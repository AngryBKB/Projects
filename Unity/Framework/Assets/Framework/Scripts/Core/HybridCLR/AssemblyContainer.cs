using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    [CreateAssetMenu(menuName = "Framework/Assets/Assembly/AssemblyContainer", fileName = nameof(AssemblyContainer), order = 5)]
    public class AssemblyContainer : ScriptableObject
    {
        public List<TextAsset> aotAssemblies = new List<TextAsset>();
        public List<TextAsset> hotAssemblies = new List<TextAsset>();
    }

    // [Serializable]
    // public struct AssemblyDefinition
    // {
    //     public TextAsset asset;
    //     public AssemblyLoadPolicy policy;
    // }
    //
    // public enum AssemblyLoadPolicy
    // {
    //     Application,
    //     Hot,
    // }
}