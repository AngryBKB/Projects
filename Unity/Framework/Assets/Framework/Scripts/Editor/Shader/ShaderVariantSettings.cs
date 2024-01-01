using UnityEngine;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/Shader/Settings", fileName = nameof(ShaderVariantSettings), order = 6)]

    public class ShaderVariantSettings : ScriptableObject
    {
        public string savePath;
        public int maxOnceProcessCount = 100;
    }
}