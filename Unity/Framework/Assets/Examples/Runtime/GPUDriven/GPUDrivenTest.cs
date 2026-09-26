using System;
using System.Collections.Generic;
using Examples;
using Framework.Core;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GPUDrivenTest : MonoBehaviour {
    [SerializeField]
    private ComputeShader computeShader;
    
    [SerializeField]
    private Transform plane;

    [SerializeField]
    private Mesh mesh;

    [SerializeField]
    private Material material;
    
    [SerializeField]
    private Texture2D[] minMaxHeightTextures;

    [SerializeField]
    private bool enableFrustumCull = true;

    [SerializeField]
    private bool fixLODConnectSeam = true;
    
    [SerializeField]
    private bool useInstance;

    [SerializeField]
    private bool useComputeShader;

    [SerializeField]
    private bool drawGizmo;

    [SerializeField]
    private RawImage rawImage;
    
    private readonly Queue<Vector3Int> consumeList = new Queue<Vector3Int>();
    private readonly List<Vector3Int> finalList = new List<Vector3Int>();
    private readonly int[] sizes = new int[6] { 160, 80, 40, 20, 10, 5 };
    private readonly int[] cellSize = new int[6] { 64, 128, 256, 512, 1024, 2048 };
    private readonly List<Vector3Int> maxNodePoss = new List<Vector3Int>(25);
    private readonly List<Vector2Int> maxNodePoss2 = new List<Vector2Int>(25);

    private readonly List<RenderPatch> renderPatches = new List<RenderPatch>();

    private readonly Plane[] cameraFrustumPlanes = new Plane[6];
    private readonly Vector4[] cameraFrustumPlanesV4 = new Vector4[6];
    private readonly List<Transform> renders = new List<Transform>();
    private readonly List<Transform> caches = new List<Transform>();

    private readonly List<CBound> boundsList = new List<CBound>();
    private Camera cachedCamera;
    private Transform cameraTransform;
    private readonly uint[] args = new uint[5] { 0, 0, 0, 0, 0 };
    private ComputeBuffer argsBuffer;

    private int traverseQuadTreeKernel;
    private int buildLodMapKernal;
    private int buildPatchesKernal;
    private static readonly int consumeNodeListId = Shader.PropertyToID("ConsumeNodeList");
    private static readonly int appendNodeListId = Shader.PropertyToID("AppendNodeList");
    private static readonly int finalNodeListId = Shader.PropertyToID("FinalNodeList");
    private static readonly int culledRenderPatchBufferId = Shader.PropertyToID("CulledRenderPatchList");
    private static readonly int cameraPositionId = Shader.PropertyToID("CameraPosition");
    private static readonly int cameraFrustumPlanesId = Shader.PropertyToID("CameraFrustumPlanes");
    private ComputeBuffer consumeNodeBuffers;
    private ComputeBuffer appendNodeBuffers;
    private ComputeBuffer finalNodeBuffers;
    private ComputeBuffer culledRenderPatchBuffers;
    private ComputeBuffer indirectBuffers;

    private CommandBuffer commandBuffer;
    private int MaxNodeBufferSize = 200;
    private readonly float[][] lodMapArr = new float[160][];
    private RenderTexture lodMapRT;
    private RenderTexture minMaxHeightMapRT;
    
    [SerializeField]
    private Bounds meshBounds = new Bounds(Vector3.zero, new Vector3(10240, 2048, 10240));

    #if UNITY_EDITOR
    private void OnValidate() {
        if (Application.isPlaying) {
            ApplySetting();
        }
    }
    #endif

    private void OnEnable() {
        if (GameApplication.hasInstance)
        {
            cachedCamera = CameraManager.Instance.main.GetCamera();
        }
        else
        {
            cachedCamera = Camera.main;
        }
        
        cameraTransform = cachedCamera.transform;
        for (var i = 0; i < 5; i++) {
            for (var j = 0; j < 5; j++) {
                maxNodePoss.Add(new Vector3Int(i, j, 5));
                maxNodePoss2.Add(new Vector2Int(i, j));
            }
        }
        
        traverseQuadTreeKernel = computeShader.FindKernel("CSTraverseQuadTree");
        buildLodMapKernal = computeShader.FindKernel("CSBuildLodMap");
        buildPatchesKernal = computeShader.FindKernel("CSBuildPatches");
        
        argsBuffer = new ComputeBuffer(1, args.Length * sizeof(uint), ComputeBufferType.IndirectArguments);
        
        args[0] = mesh.GetIndexCount(0);
        args[2] = mesh.GetIndexStart(0);
        args[3] = mesh.GetBaseVertex(0);
        argsBuffer.SetData(args);

        consumeNodeBuffers = new ComputeBuffer(MaxNodeBufferSize, 8, ComputeBufferType.Append);
        appendNodeBuffers = new ComputeBuffer(MaxNodeBufferSize, 8, ComputeBufferType.Append);
        finalNodeBuffers = new ComputeBuffer(MaxNodeBufferSize, 12, ComputeBufferType.Append);
        culledRenderPatchBuffers = new ComputeBuffer(MaxNodeBufferSize * 64, 16, ComputeBufferType.Append);

        indirectBuffers = new ComputeBuffer(3, 4, ComputeBufferType.IndirectArguments);
        indirectBuffers.SetData(new uint[] { 1, 1, 1 });

        var worldLodParams = new Vector4[6];
        var worldSize = 10240f;
        var nodeCount = 5;
        for (var i = 5; i >= 0; i--) {
            var par = new Vector4();
            par.x = worldSize / nodeCount;
            par.y = nodeCount;
            par.z = (int)Mathf.Pow(2, i);
            worldLodParams[i] = par;
            
            nodeCount *= 2;
        }
        
        computeShader.SetVectorArray("WorldLodParams", worldLodParams);

        commandBuffer = new CommandBuffer();
                
        computeShader.SetBuffer(traverseQuadTreeKernel, finalNodeListId, finalNodeBuffers);

        var finalNodeList2Id = Shader.PropertyToID("FinalNodeList2");
        computeShader.SetBuffer(buildLodMapKernal, finalNodeList2Id, finalNodeBuffers);
        computeShader.SetBuffer(buildPatchesKernal, finalNodeList2Id, finalNodeBuffers);
        computeShader.SetBuffer(buildPatchesKernal, culledRenderPatchBufferId, culledRenderPatchBuffers);

        var minMaxHeightMapId = Shader.PropertyToID("MinMaxHeightMap");
        minMaxHeightMapRT = CreateRenderTextureWithMipTextures(minMaxHeightTextures, RenderTextureFormat.RG32);
        computeShader.SetTexture(traverseQuadTreeKernel, minMaxHeightMapId, minMaxHeightMapRT);
        computeShader.SetTexture(buildPatchesKernal, minMaxHeightMapId, minMaxHeightMapRT);

        var lodMapId = Shader.PropertyToID("LodMap");
        lodMapRT = CreateRenderTexture(160, 160, RenderTextureFormat.R8);
        computeShader.SetTexture(buildLodMapKernal, lodMapId, lodMapRT);
        computeShader.SetTexture(buildPatchesKernal, lodMapId, lodMapRT);

        if (rawImage != null) {
            rawImage.texture = lodMapRT;
        }

        material.SetBuffer("PatchList", culledRenderPatchBuffers);

        for (var i = 0; i < 160; i++) {
            lodMapArr[i] = new float[160];
        }
        
        ApplySetting();
    }

    private static RenderTexture CreateRenderTextureWithMipTextures(Texture2D[] mipmaps, RenderTextureFormat format) {
        var mip0 = mipmaps[0];
        var descriptor = new RenderTextureDescriptor(mip0.width, mip0.height, format, 0, mipmaps.Length);
        descriptor.autoGenerateMips = false;
        descriptor.useMipMap = true;
        var rt = new RenderTexture(descriptor);
        rt.filterMode = mip0.filterMode;
        rt.Create();
        for (var i = 0; i < mipmaps.Length; i++) {
            Graphics.CopyTexture(mipmaps[i], 0, 0, rt, 0, i);
        }

        return rt;
    }

    private static RenderTexture CreateRenderTexture(int width, int height, RenderTextureFormat format) {
        var descriptor = new RenderTextureDescriptor(width, height, format, 0, 1);
        descriptor.autoGenerateMips = false;
        descriptor.useMipMap = false;
        descriptor.enableRandomWrite = true;
        var rt = new RenderTexture(descriptor);
        rt.filterMode = FilterMode.Point;
        rt.Create();
        return rt;
    }

    private void LateUpdate() {
        GeometryUtility.CalculateFrustumPlanes(cachedCamera, cameraFrustumPlanes);

        if (useComputeShader) {
            commandBuffer.Clear();
            commandBuffer.SetBufferCounterValue(finalNodeBuffers, 0);
            commandBuffer.SetBufferCounterValue(appendNodeBuffers, 0);
            commandBuffer.SetBufferCounterValue(culledRenderPatchBuffers, 0);
            commandBuffer.SetBufferCounterValue(consumeNodeBuffers, (uint)maxNodePoss2.Count);
            commandBuffer.SetBufferData(consumeNodeBuffers, maxNodePoss2);
            
            commandBuffer.SetComputeVectorParam(computeShader, cameraPositionId, cameraTransform.position);

            for (var i = 0; i < cameraFrustumPlanes.Length; i++) {
                var frustumPlane = cameraFrustumPlanes[i];
                var normal = frustumPlane.normal;
                cameraFrustumPlanesV4[i] = new Vector4(normal.x, normal.y, normal.z, frustumPlane.distance);
            }

            commandBuffer.SetComputeVectorArrayParam(computeShader, cameraFrustumPlanesId, cameraFrustumPlanesV4);
            
            var t1 = consumeNodeBuffers;
            var t2 = appendNodeBuffers;
            
            for (var i = 5; i >= 0; i--) {
                commandBuffer.SetComputeIntParam(computeShader, "TraverseQuadTreeLod", i);
                commandBuffer.SetComputeBufferParam(computeShader, traverseQuadTreeKernel, consumeNodeListId, t1);
                commandBuffer.SetComputeBufferParam(computeShader, traverseQuadTreeKernel, appendNodeListId, t2);
                
                commandBuffer.CopyCounterValue(t1, indirectBuffers, 0);
                commandBuffer.DispatchCompute(computeShader, traverseQuadTreeKernel, indirectBuffers, 0);
                (t1, t2) = (t2, t1);
            }
            
            commandBuffer.CopyCounterValue(finalNodeBuffers, indirectBuffers, 0);
            commandBuffer.DispatchCompute(computeShader, buildLodMapKernal, indirectBuffers, 0);
            commandBuffer.DispatchCompute(computeShader, buildPatchesKernal, indirectBuffers, 0);
            
            commandBuffer.CopyCounterValue(culledRenderPatchBuffers, argsBuffer, 4);

            Graphics.ExecuteCommandBuffer(commandBuffer);
            
            Graphics.DrawMeshInstancedIndirect(mesh, 0, material, meshBounds, argsBuffer);

            // var argss = new uint[5];
            // argsBuffer.GetData(argss);
            // var arr = new RenderPatch[argss[1]];
            // culledRenderPatchBuffers.GetData(arr);

            // finalList.Clear();
            // var argss = new uint[3];
            // indirectBuffers.GetData(argss);
            // var arr = new Vector3Int[argss[0]];
            // finalNodeBuffers.GetData(arr);
            // finalList.AddRange(arr);
        }
        else {
            foreach (var render in renders) {
                render.gameObject.SetActive(false);
                caches.Add(render);
            }

            boundsList.Clear();
            consumeList.Clear();
            finalList.Clear();
            renderPatches.Clear();
            for (var i = 0; i < lodMapArr.Length; i++)
            {
                var lodMap = lodMapArr[i];
                Array.Clear(lodMap, 0, lodMap.Length);
            }
            
            foreach (var node in maxNodePoss) {
                consumeList.Enqueue(node);
            }

            for (var i = 5; i >= 0; i--) {
                TraverseQuadTree(i);
            }

            foreach (var node in finalList) {
                BuildLodMap(node);
            }
            
            foreach (var node in finalList) {
                PatchNode(node);
            }

            if (useInstance) {
                var count = renderPatches.Count;
                args[1] = (uint)count;
                argsBuffer.SetData(args);
                
                culledRenderPatchBuffers.SetData(renderPatches);
                Graphics.DrawMeshInstancedIndirect(mesh, 0, material, meshBounds, argsBuffer);
            }
            else {
                foreach (var renderPatch in renderPatches) {
                    DrawPatch(renderPatch);
                }
            }
        }
    }

    (Vector2Int, Vector2Int) GetSectorBounds(Vector3Int node) {
        var sectorCount = Mathf.RoundToInt(Mathf.Pow(2, node.z));
        var sectorMin = new Vector2Int(node.x, node.y) * sectorCount;
        var sectorMax = new Vector2Int(sectorMin.x + sectorCount - 1, sectorMin.y + sectorCount - 1);
        return (sectorMin, sectorMax);
    }
    
    private void BuildLodMap(Vector3Int node) {
        var lod = node.z;
        var (min, max) = GetSectorBounds(node);
        for (var x = min.x; x <= max.x; x++)
        {
            for (var y = min.y; y <= max.y; y++)
            {
                lodMapArr[x][y] = lod / 5f;
            }
        }
    }
    
    int GetSectorLod(Vector2Int sectorLoc)
    {
        if (sectorLoc.x < 0 || sectorLoc.y < 0 || sectorLoc.x >= 160 || sectorLoc.y >= 160)
        {
            return 0;
        }

        return Mathf.RoundToInt(lodMapArr[sectorLoc.x][sectorLoc.y] * 5);
    }

    private void SetLodDeltas(ref RenderPatch patch, Vector3Int node, Vector2Int offset) {
        var lod = node.z;
        var (min, max) = GetSectorBounds(node);

        //左
        if (offset.x == 0) {
            var delta = GetSectorLod(min + new Vector2Int(-1, 0)) - lod;
            if (delta > 0)
            {
                patch.lodDelta += (uint)delta;
            }
        }

        //下
        if (offset.y == 0) {
            var delta = GetSectorLod(min + new Vector2Int(0, -1)) - lod;
            if (delta > 0)
            {
                patch.lodDelta += (uint)delta << 8;
            }
        }

        //右
        if (offset.x == 7) {
            var delta = GetSectorLod(max + new Vector2Int(1, 0)) - lod;
            if (delta > 0)
            {
                patch.lodDelta += (uint)delta << 16;
            }
        }

        //上
        if (offset.y == 7) {
            var delta = GetSectorLod(max + new Vector2Int(0, 1)) - lod;
            if (delta > 0)
            {
                patch.lodDelta += (uint)delta << 24;
            }
        }
    }
    
    private void PatchNode(Vector3Int node) {
        var nodePosition = GetNodePositionWS2(node);
        var minMaxHeightTexture = minMaxHeightTextures[node.z];

        var patchSize = cellSize[node.z] / 8;
        for (var i = 0; i < 8; i++) {
            for (var j = 0; j < 8; j++) {
                var offset = new Vector2(i - 3.5f, j - 3.5f) * patchSize;
                var patchPosition = nodePosition + offset;
                var renderPatch = new RenderPatch(patchPosition, (uint)node.z);

                var patchLocal = new Vector2Int(node.x, node.y) * 8 + new Vector2Int(i, j);
                var color = minMaxHeightTexture.GetPixel(patchLocal.x, patchLocal.y);
                var minHeight = color.r * 2048;
                var maxHeight = color.g * 2048;
                var center = (minHeight + maxHeight) / 2;
                var height = maxHeight - minHeight;
                
                var bounds = new Bounds(new Vector3(patchPosition.x, center, patchPosition.y), new Vector3(patchSize, height, patchSize));
                if (FrustumCull(bounds)) {
                    boundsList.Add(new CBound(bounds, true));
                    continue;
                }
                
                SetLodDeltas(ref renderPatch, node, new Vector2Int(i, j));

                boundsList.Add(new CBound(bounds, false));
                renderPatches.Add(renderPatch);
            }
        }
    }

    private bool FrustumCull(Bounds bounds) {
        if (enableFrustumCull) {
            for (var i = 0; i < cameraFrustumPlanes.Length; i++) {
                if (FrustumCull(cameraFrustumPlanes[i], bounds)) {
                    return true;
                }
            }
        }
        
        return false;
    }

    private bool FrustumCull(Plane p, Bounds bounds) {
        var center = bounds.center;
        var extents = bounds.extents;
        return FrustumCull(p, center + new Vector3(extents.x, extents.y, extents.z)) 
               && FrustumCull(p, center + new Vector3(extents.x, extents.y, -extents.z))
               && FrustumCull(p, center + new Vector3(extents.x, -extents.y, -extents.z))
               && FrustumCull(p, center + new Vector3(extents.x, -extents.y, extents.z))
               && FrustumCull(p, center + new Vector3(-extents.x, extents.y, extents.z)) 
               && FrustumCull(p, center + new Vector3(-extents.x, extents.y, -extents.z))
               && FrustumCull(p, center + new Vector3(-extents.x, -extents.y, -extents.z))
               && FrustumCull(p, center + new Vector3(-extents.x, -extents.y, extents.z));
    }

    private bool FrustumCull(Plane p, Vector3 point) {
        return Vector3.Dot(p.normal, point) + p.distance < 0;
    }

    private void DrawPatch(RenderPatch renderPatch) {
         Transform target;
         var count = caches.Count;
         if (count > 0) {
             var last = count - 1;
             target = caches[last];
             target.gameObject.SetActive(true);
             caches.RemoveAt(last);
         }
         else {
             target = Instantiate(plane);
             renders.Add(target);
         }

         target.localScale = new Vector3(1, 0, 1) * MathF.Pow(2, renderPatch.lod) + Vector3.up;
         target.position = new Vector3(renderPatch.position.x, 0, renderPatch.position.y);
    }
    
    private void TraverseQuadTree(int lod) {
        while (consumeList.Count > 0) {
            var node = consumeList.Peek();
            if (node.z != lod) {
                break;
            }
            
            consumeList.Dequeue();
            if (lod > 0 && EvaluateNode(node)) {
                consumeList.Enqueue(new Vector3Int(node.x * 2, node.y * 2, lod - 1));
                consumeList.Enqueue(new Vector3Int(node.x * 2 + 1, node.y * 2, lod - 1));
                consumeList.Enqueue(new Vector3Int(node.x * 2 + 1, node.y * 2 + 1, lod - 1));
                consumeList.Enqueue(new Vector3Int(node.x * 2, node.y * 2 + 1, lod - 1));
            }
            else {
                finalList.Add(new Vector3Int(node.x, node.y, lod));
            }
        }
    }
    
    private bool EvaluateNode(Vector3Int node) {
        var pos = GetNodePositionWS(node);
        var distance = Vector3.Distance(pos, cameraTransform.position);
        if (distance <= cellSize[node.z] * 1.4143f) {
            return true;
        }
            
        return false;
    }

    private Vector2 GetNodePositionWS2(Vector3Int node) {
        var cell = cellSize[node.z];
        var size = sizes[node.z];
        var x = node.x - size * 0.5f + 0.5f;
        var y = node.y - size * 0.5f + 0.5f;
        return new Vector2(x, y) * cell;
    }
    
    private Vector3 GetNodePositionWS(Vector3Int node) {
        var position = GetNodePositionWS2(node);
        var color = minMaxHeightTextures[node.z + 3].GetPixel(node.x, node.y);
        return new Vector3(position.x, (color.g + color.r) * 0.5f * 2048, position.y);
    }

    private void ApplySetting() {
        if (enableFrustumCull) {
            computeShader.EnableKeyword("ENABLE_FRUS_CULL");
        }
        else {
            computeShader.DisableKeyword("ENABLE_FRUS_CULL");
        }

        if (fixLODConnectSeam) {
            material.EnableKeyword("ENABLE_FIX_LOD_CONNECT_SEAM");
        }
        else {
            material.DisableKeyword("ENABLE_FIX_LOD_CONNECT_SEAM");
        }
    }
    
#if UNITY_EDITOR
    private void OnDrawGizmos() {
        if (!drawGizmo) {
            return;
        }
        
        foreach (var node in finalList) {
            var pos = GetNodePositionWS(node);
            var cell = cellSize[node.z];
            Handles.DrawWireCube(pos, new Vector3(cell, 1, cell));
        }

        // foreach (var bound in boundsList) {
        //     Handles.color = bound.cull ? Color.red : Color.green;
        //     Handles.DrawWireCube(bound.bound.center, bound.bound.size);
        // }
    }
#endif

    public readonly struct CBound {
        public readonly Bounds bound;
        public readonly bool cull;
        public CBound(Bounds bound, bool cull) {
            this.bound = bound;
            this.cull = cull;
        }
    }
    
    public struct RenderPatch {
        public Vector2 position;
        public uint lod;
        public uint lodDelta;
        
        public RenderPatch(Vector2 position, uint lod) {
            this.position = position;
            this.lod = lod;
            lodDelta = 0;
        }
    }

    private void OnDisable() {
        argsBuffer.Release();
        consumeNodeBuffers.Dispose();
        appendNodeBuffers.Dispose();
        finalNodeBuffers.Dispose();
        culledRenderPatchBuffers.Dispose();
        indirectBuffers.Dispose();
        commandBuffer.Dispose();
        
        minMaxHeightMapRT.Release();
        lodMapRT.Release();
        Array.Clear(args, 0, args.Length);
        
        maxNodePoss.Clear();
        maxNodePoss2.Clear();
    }
}