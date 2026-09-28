using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GPUTerrain/Asset", fileName = "GPUTerrainAsset")]
    public class GPUTerrainAsset : ScriptableObject
    {
        [SerializeField]
        public float worldSize = 10240;

        [SerializeField]
        public float worldHeight = 2048;

        [SerializeField]
        public Material material;

        [SerializeField]
        public ComputeShader computeShader;

        [SerializeField]
        public Texture2D[] minMaxHeightTextures;

        [SerializeField]
        public bool enableFrustumCull = true;

        [SerializeField]
        public bool fixLODConnectSeam = true;
    }
}
