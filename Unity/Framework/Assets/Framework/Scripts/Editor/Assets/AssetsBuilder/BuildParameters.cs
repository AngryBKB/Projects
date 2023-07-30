using UnityEditor;

namespace Framework.Editor
{
    public struct BuildParameters
    {
        public bool force;
        public BuildTarget buildTarget;
        public AssetSettings assetSettings;
    }
}