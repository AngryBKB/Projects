using UnityEngine;

[CreateAssetMenu(menuName = "GPUTerrain/Asset", fileName = "GPUTerrainAsset")]
public class GPUTerrainAsset : ScriptableObject {
    [SerializeField]
    private float worldSize = 10240;
    
    [SerializeField]
    private float worldHeight = 2048;
    
    [SerializeField]
    private Mesh mesh;

    [SerializeField]
    private int subMesh;

    [SerializeField]
    private Material material;
    
    [SerializeField]
    private ComputeShader computeShader;
}