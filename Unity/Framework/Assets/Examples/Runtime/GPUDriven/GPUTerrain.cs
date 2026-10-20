using System;
using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Examples
{
    public class GPUTerrain : MonoBehaviour
    {
        [SerializeField]
        private GPUTerrainAsset asset;

        private int traverseQuadTreeKernel;
        private int buildLodMapKernel;
        private int buildPatchesKernel;
        private static readonly int consumeNodeListId = Shader.PropertyToID("ConsumeNodeList");
        private static readonly int appendNodeListId = Shader.PropertyToID("AppendNodeList");
        private static readonly int finalNodeListId = Shader.PropertyToID("FinalNodeList");
        private static readonly int culledRenderPatchBufferId = Shader.PropertyToID("CulledRenderPatchList");
        private static readonly int cameraPositionId = Shader.PropertyToID("CameraPosition");
        private static readonly int cameraFrustumPlanesId = Shader.PropertyToID("CameraFrustumPlanes");
        private static readonly int positionOffset = Shader.PropertyToID("PositionOffset");

        private ComputeBuffer consumeNodeBuffers;
        private ComputeBuffer appendNodeBuffers;
        private ComputeBuffer finalNodeBuffers;
        private ComputeBuffer culledRenderPatchBuffers;
        private ComputeBuffer indirectBuffers;

        private CommandBuffer commandBuffer;
        private const int MaxNodeBufferSize = 200;
        private RenderTexture lodMapRT;
        private RenderTexture minMaxHeightMapRT;
        private Mesh mesh;
        private readonly Plane[] cameraFrustumPlanes = new Plane[6];
        private readonly Vector4[] cameraFrustumPlanesV4 = new Vector4[6];
        private ComputeBuffer argsBuffer;
        private Camera cachedCamera;
        private Transform cameraTransform;
        private readonly List<Vector2Int> maxNodePoss = new List<Vector2Int>(25);

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                ApplySetting();
            }
        }
#endif

        private void Awake()
        {
            if (GameApplication.hasInstance)
            {
                cachedCamera = CameraManager.Instance.main.GetCamera();
            }
            else
            {
                cachedCamera = Camera.main;
            }
            
            cameraTransform = cachedCamera.transform;
            
            const float gridSize = 0.5f;
            const int gridCount = 16;
            mesh = MeshHelper.CreatePlane(gridSize, gridCount, gridSize, gridCount);
        }

        private void OnEnable()
        {
            for (var i = 0; i < 5; i++)
            {
                for (var j = 0; j < 5; j++)
                {
                    maxNodePoss.Add(new Vector2Int(i, j));
                }
            }

            var computeShader = asset.computeShader;
            traverseQuadTreeKernel = computeShader.FindKernel("CSTraverseQuadTree");
            buildLodMapKernel = computeShader.FindKernel("CSBuildLodMap");
            buildPatchesKernel = computeShader.FindKernel("CSBuildPatches");

            var args = new uint[5] { 0, 0, 0, 0, 0 };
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
            for (var i = 5; i >= 0; i--)
            {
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
            computeShader.SetBuffer(buildLodMapKernel, finalNodeList2Id, finalNodeBuffers);
            computeShader.SetBuffer(buildPatchesKernel, finalNodeList2Id, finalNodeBuffers);
            computeShader.SetBuffer(buildPatchesKernel, culledRenderPatchBufferId, culledRenderPatchBuffers);

            var minMaxHeightMapId = Shader.PropertyToID("MinMaxHeightMap");
            minMaxHeightMapRT = RenderTextureHelper.CreateRenderTextureWithMipTextures(asset.minMaxHeightTextures, RenderTextureFormat.RG32);
            computeShader.SetTexture(traverseQuadTreeKernel, minMaxHeightMapId, minMaxHeightMapRT);
            computeShader.SetTexture(buildPatchesKernel, minMaxHeightMapId, minMaxHeightMapRT);

            var lodMapId = Shader.PropertyToID("LodMap");
            lodMapRT = RenderTextureHelper.CreateRenderTexture(160, 160, RenderTextureFormat.R8);
            computeShader.SetTexture(buildLodMapKernel, lodMapId, lodMapRT);
            computeShader.SetTexture(buildPatchesKernel, lodMapId, lodMapRT);

            asset.material.SetBuffer("PatchList", culledRenderPatchBuffers);

            ApplySetting();
        }

        private void ApplySetting()
        {
            if (asset.enableFrustumCull)
            {
                asset.computeShader.EnableKeyword("ENABLE_FRUS_CULL");
            }
            else
            {
                asset.computeShader.DisableKeyword("ENABLE_FRUS_CULL");
            }

            if (asset.fixLODConnectSeam)
            {
                asset.material.EnableKeyword("ENABLE_FIX_LOD_CONNECT_SEAM");
            }
            else
            {
                asset.material.DisableKeyword("ENABLE_FIX_LOD_CONNECT_SEAM");
            }
        }

        private void LateUpdate()
        {
            GeometryUtility.CalculateFrustumPlanes(cachedCamera, cameraFrustumPlanes);

            commandBuffer.Clear();
            commandBuffer.SetBufferCounterValue(finalNodeBuffers, 0);
            commandBuffer.SetBufferCounterValue(appendNodeBuffers, 0);
            commandBuffer.SetBufferCounterValue(culledRenderPatchBuffers, 0);
            commandBuffer.SetBufferCounterValue(consumeNodeBuffers, (uint)maxNodePoss.Count);
            commandBuffer.SetBufferData(consumeNodeBuffers, maxNodePoss);

            var computeShader = asset.computeShader;
            commandBuffer.SetComputeVectorParam(computeShader, cameraPositionId, cameraTransform.position);

            for (var i = 0; i < cameraFrustumPlanes.Length; i++)
            {
                var frustumPlane = cameraFrustumPlanes[i];
                var normal = frustumPlane.normal;
                cameraFrustumPlanesV4[i] = new Vector4(normal.x, normal.y, normal.z, frustumPlane.distance);
            }

            commandBuffer.SetComputeVectorArrayParam(computeShader, cameraFrustumPlanesId, cameraFrustumPlanesV4);

            var t1 = consumeNodeBuffers;
            var t2 = appendNodeBuffers;

            for (var i = 5; i >= 0; i--)
            {
                commandBuffer.SetComputeIntParam(computeShader, "TraverseQuadTreeLod", i);
                commandBuffer.SetComputeBufferParam(computeShader, traverseQuadTreeKernel, consumeNodeListId, t1);
                commandBuffer.SetComputeBufferParam(computeShader, traverseQuadTreeKernel, appendNodeListId, t2);

                commandBuffer.CopyCounterValue(t1, indirectBuffers, 0);
                commandBuffer.DispatchCompute(computeShader, traverseQuadTreeKernel, indirectBuffers, 0);
                (t1, t2) = (t2, t1);
            }

            commandBuffer.CopyCounterValue(finalNodeBuffers, indirectBuffers, 0);
            commandBuffer.DispatchCompute(computeShader, buildLodMapKernel, indirectBuffers, 0);
            commandBuffer.DispatchCompute(computeShader, buildPatchesKernel, indirectBuffers, 0);

            commandBuffer.CopyCounterValue(culledRenderPatchBuffers, argsBuffer, 4);

            Graphics.ExecuteCommandBuffer(commandBuffer);

            var position = transform.position;
            asset.material.SetVector(positionOffset, position);

            var meshBounds = new Bounds(new Vector3(0, 1024, 0) + position, new Vector3(10240, 2048, 10240));
            Graphics.DrawMeshInstancedIndirect(mesh, 0, asset.material, meshBounds, argsBuffer);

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

        private void OnDisable()
        {
            argsBuffer.Release();
            consumeNodeBuffers.Dispose();
            appendNodeBuffers.Dispose();
            finalNodeBuffers.Dispose();
            culledRenderPatchBuffers.Dispose();
            indirectBuffers.Dispose();
            commandBuffer.Dispose();

            minMaxHeightMapRT.Release();
            lodMapRT.Release();

            maxNodePoss.Clear();
        }

        private void OnDestroy()
        {
            if (mesh != null)
            {
                Destroy(mesh);
                mesh = null;
            }
        }
    }
}
