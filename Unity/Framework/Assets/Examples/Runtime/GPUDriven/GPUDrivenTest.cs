using System;
using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Examples
{
    [DefaultExecutionOrder(100000)]
    public class GPUDrivenTest : MonoBehaviour
    {
        [SerializeField]
        private GPUTerrain gpuTerrainPrefab;

        [SerializeField]
        private Transform plane;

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

        private GPUTerrain gpuTerrain;
        
        private readonly Queue<Vector3Int> consumeList = new Queue<Vector3Int>();
        private readonly List<Vector3Int> finalList = new List<Vector3Int>();
        private readonly int[] sizes = new int[6] { 160, 80, 40, 20, 10, 5 };
        private readonly int[] cellSize = new int[6] { 64, 128, 256, 512, 1024, 2048 };
        private readonly List<Vector2Int> maxNodePoss = new List<Vector2Int>(25);

        private readonly List<RenderPatch> renderPatches = new List<RenderPatch>();

        private readonly Plane[] cameraFrustumPlanes = new Plane[6];
        private readonly List<Transform> renders = new List<Transform>();
        private readonly List<Transform> caches = new List<Transform>();

        private readonly List<CBound> boundsList = new List<CBound>();
        private Camera cachedCamera;
        private Transform cameraTransform;
        private Mesh mesh;
        private readonly uint[] args = new uint[5] { 0, 0, 0, 0, 0 };
        private ComputeBuffer argsBuffer;

        private ComputeBuffer culledRenderPatchBuffers;

        private int MaxNodeBufferSize = 200;
        private float[][] lodMapArr;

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
            const float gridSize = 0.5f;
            const int gridCount = 16;
            mesh = MeshHelper.CreatePlane(gridSize, gridCount, gridSize, gridCount);
            plane.GetComponent<MeshFilter>().sharedMesh = mesh;

            gpuTerrain = Instantiate(gpuTerrainPrefab, transform);
            gpuTerrain.gameObject.hideFlags = HideFlags.NotEditable;
            
            if (GameApplication.hasInstance)
            {
                cachedCamera = CameraManager.Instance.main.GetCamera();
            }
            else
            {
                cachedCamera = Camera.main;
            }

            cameraTransform = cachedCamera.transform;
            lodMapArr = new float[sizes[0]][];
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
            
            for (var i = 0; i < lodMapArr.Length; i++)
            {
                lodMapArr[i] = new float[160];
            }

            argsBuffer = new ComputeBuffer(1, args.Length * sizeof(uint), ComputeBufferType.IndirectArguments);

            args[0] = mesh.GetIndexCount(0);
            args[2] = mesh.GetIndexStart(0);
            args[3] = mesh.GetBaseVertex(0);
            argsBuffer.SetData(args);
            
            culledRenderPatchBuffers = new ComputeBuffer(MaxNodeBufferSize * 64, 16, ComputeBufferType.Append);
            material.SetBuffer("PatchList", culledRenderPatchBuffers);
            ApplySetting();
        }

        private void LateUpdate()
        {
            if (!useComputeShader)
            {
                GeometryUtility.CalculateFrustumPlanes(cachedCamera, cameraFrustumPlanes);
                foreach (var render in renders)
                {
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

                foreach (var node in maxNodePoss)
                {
                    consumeList.Enqueue(new Vector3Int(node.x, node.y, 5));
                }

                TraverseQuadTree();
                
                foreach (var node in finalList)
                {
                    BuildLodMap(node);
                }

                foreach (var node in finalList)
                {
                    PatchNode(node);
                }

                if (useInstance)
                {
                    var count = renderPatches.Count;
                    args[1] = (uint)count;
                    argsBuffer.SetData(args);

                    culledRenderPatchBuffers.SetData(renderPatches);
                    
                    var meshBounds = new Bounds(new Vector3(0, 1024, 0), new Vector3(10240, 2048, 10240));
                    Graphics.DrawMeshInstancedIndirect(mesh, 0, material, meshBounds, argsBuffer);
                }
                else
                {
                    foreach (var renderPatch in renderPatches)
                    {
                        DrawPatch(renderPatch);
                    }
                }
            }
        }

        (Vector2Int, Vector2Int) GetSectorBounds(Vector3Int node)
        {
            var sectorCount = Mathf.RoundToInt(Mathf.Pow(2, node.z));
            var sectorMin = new Vector2Int(node.x, node.y) * sectorCount;
            var sectorMax = new Vector2Int(sectorMin.x + sectorCount - 1, sectorMin.y + sectorCount - 1);
            return (sectorMin, sectorMax);
        }

        private void BuildLodMap(Vector3Int node)
        {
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

        private void SetLodDeltas(ref RenderPatch patch, Vector3Int node, Vector2Int offset)
        {
            var lod = node.z;
            var (min, max) = GetSectorBounds(node);

            //左
            if (offset.x == 0)
            {
                var delta = GetSectorLod(min + new Vector2Int(-1, 0)) - lod;
                if (delta > 0)
                {
                    patch.lodDelta += (uint)delta;
                }
            }

            //下
            if (offset.y == 0)
            {
                var delta = GetSectorLod(min + new Vector2Int(0, -1)) - lod;
                if (delta > 0)
                {
                    patch.lodDelta += (uint)delta << 8;
                }
            }

            //右
            if (offset.x == 7)
            {
                var delta = GetSectorLod(max + new Vector2Int(1, 0)) - lod;
                if (delta > 0)
                {
                    patch.lodDelta += (uint)delta << 16;
                }
            }

            //上
            if (offset.y == 7)
            {
                var delta = GetSectorLod(max + new Vector2Int(0, 1)) - lod;
                if (delta > 0)
                {
                    patch.lodDelta += (uint)delta << 24;
                }
            }
        }

        private void PatchNode(Vector3Int node)
        {
            var nodePosition = GetNodePositionWS2(node);
            var minMaxHeightTexture = minMaxHeightTextures[node.z];

            var patchSize = cellSize[node.z] / 8;
            for (var i = 0; i < 8; i++)
            {
                for (var j = 0; j < 8; j++)
                {
                    var offset = new Vector2(i - 3.5f, j - 3.5f) * patchSize;
                    var patchPosition = nodePosition + offset;
                    var renderPatch = new RenderPatch(patchPosition, (uint)node.z);

                    var patchLocal = new Vector2Int(node.x, node.y) * 8 + new Vector2Int(i, j);
                    var color = minMaxHeightTexture.GetPixel(patchLocal.x, patchLocal.y);
                    var minHeight = color.r * 2048;
                    var maxHeight = color.g * 2048;
                    var center = (minHeight + maxHeight) / 2;
                    var height = maxHeight - minHeight;
                    const float heightPadding = 80f;
                    var xzPadding = 0.5f * Mathf.Pow(2f, node.z);
                    var padding = new Vector3(xzPadding, heightPadding, xzPadding) * 2;

                    var bounds = new Bounds(new Vector3(patchPosition.x, center, patchPosition.y), new Vector3(patchSize, height, patchSize) + padding);
                    if (Cull(bounds))
                    {
                        boundsList.Add(new CBound(bounds, true));
                        continue;
                    }

                    SetLodDeltas(ref renderPatch, node, new Vector2Int(i, j));

                    boundsList.Add(new CBound(bounds, false));
                    renderPatches.Add(renderPatch);
                }
            }
        }

        private bool Cull(Bounds bounds)
        {
            if (enableFrustumCull)
            {
                if (FrustumCull(bounds))
                {
                    return true;
                }
            }
            
            return false;
        }
        private bool FrustumCull(Bounds bounds)
        {
            var minPos = bounds.center - bounds.extents;
            var maxPos = bounds.center + bounds.extents;
            for (var i = 0; i < cameraFrustumPlanes.Length; i++)
            {
                var pos = minPos;
                var frustumPlane = cameraFrustumPlanes[i];
                var normal = frustumPlane.normal;
                if (normal.x >= 0)
                {
                    pos.x = maxPos.x;
                }

                if (normal.y >= 0)
                {
                    pos.y = maxPos.y;
                }

                if (normal.z >= 0)
                {
                    pos.z = maxPos.z;
                }
        
                if (FrustumCull(frustumPlane, pos))
                {
                    return true;
                }
            }

            return false;
        }

        // private bool FrustumCull(Plane p, Bounds bounds)
        // {
        //     var center = bounds.center;
        //     var extents = bounds.extents;
        //     return FrustumCull(p, center + new Vector3(extents.x, extents.y, extents.z))
        //            && FrustumCull(p, center + new Vector3(extents.x, extents.y, -extents.z))
        //            && FrustumCull(p, center + new Vector3(extents.x, -extents.y, -extents.z))
        //            && FrustumCull(p, center + new Vector3(extents.x, -extents.y, extents.z))
        //            && FrustumCull(p, center + new Vector3(-extents.x, extents.y, extents.z))
        //            && FrustumCull(p, center + new Vector3(-extents.x, extents.y, -extents.z))
        //            && FrustumCull(p, center + new Vector3(-extents.x, -extents.y, -extents.z))
        //            && FrustumCull(p, center + new Vector3(-extents.x, -extents.y, extents.z));
        // }

        private bool FrustumCull(Plane p, Vector3 point)
        {
            return Vector3.Dot(p.normal, point) + p.distance < 0;
        }

        private void DrawPatch(RenderPatch renderPatch)
        {
            Transform target;
            var count = caches.Count;
            if (count > 0)
            {
                var last = count - 1;
                target = caches[last];
                target.gameObject.SetActive(true);
                caches.RemoveAt(last);
            }
            else
            {
                target = Instantiate(plane);
                target.GetComponent<MeshFilter>().sharedMesh = mesh;
                renders.Add(target);
            }

            target.localScale = new Vector3(1, 0, 1) * MathF.Pow(2, renderPatch.lod) + Vector3.up;
            target.position = new Vector3(renderPatch.position.x, 0, renderPatch.position.y);
        }

        private void TraverseQuadTree()
        {
            while (consumeList.Count > 0)
            {
                var node = consumeList.Peek();
                consumeList.Dequeue();

                var lod = node.z;
                if (lod > 0 && EvaluateNode(node))
                {
                    var x2 = node.x * 2;
                    var y2 = node.y * 2;
                    consumeList.Enqueue(new Vector3Int(x2, y2, lod - 1));
                    consumeList.Enqueue(new Vector3Int(x2 + 1, y2, lod - 1));
                    consumeList.Enqueue(new Vector3Int(x2 + 1, y2 + 1, lod - 1));
                    consumeList.Enqueue(new Vector3Int(x2, y2 + 1, lod - 1));
                }
                else
                {
                    finalList.Add(new Vector3Int(node.x, node.y, lod));
                }
            }
        }

        private bool EvaluateNode(Vector3Int node)
        {
            var pos = GetNodePositionWS(node);
            var distance = Vector3.Distance(pos, cameraTransform.position);
            if (distance <= cellSize[node.z] * 1.4143f)
            {
                return true;
            }

            return false;
        }

        private Vector2 GetNodePositionWS2(Vector3Int node)
        {
            var cell = cellSize[node.z];
            var size = sizes[node.z];
            var x = node.x - size * 0.5f + 0.5f;
            var y = node.y - size * 0.5f + 0.5f;
            return new Vector2(x, y) * cell;
        }

        private Vector3 GetNodePositionWS(Vector3Int node)
        {
            var position = GetNodePositionWS2(node);
            var color = minMaxHeightTextures[node.z + 3].GetPixel(node.x, node.y);
            return new Vector3(position.x, (color.g + color.r) * 0.5f * 2048, position.y);
        }

        private void ApplySetting()
        {
            if (fixLODConnectSeam)
            {
                material.EnableKeyword("ENABLE_FIX_LOD_CONNECT_SEAM");
            }
            else
            {
                material.DisableKeyword("ENABLE_FIX_LOD_CONNECT_SEAM");
            }

            gpuTerrain.gameObject.SetActive(useComputeShader);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!drawGizmo)
            {
                return;
            }

            foreach (var node in finalList)
            {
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

        public readonly struct CBound
        {
            public readonly Bounds bound;
            public readonly bool cull;

            public CBound(Bounds bound, bool cull)
            {
                this.bound = bound;
                this.cull = cull;
            }
        }

        public struct RenderPatch
        {
            public Vector2 position;
            public uint lod;
            public uint lodDelta;

            public RenderPatch(Vector2 position, uint lod)
            {
                this.position = position;
                this.lod = lod;
                lodDelta = 0;
            }
        }

        private void OnDisable()
        {
            argsBuffer.Release();
            culledRenderPatchBuffers.Dispose();

            Array.Clear(args, 0, args.Length);
            for (var i = 0; i < lodMapArr.Length; i++)
            {
                lodMapArr[i] = null;
            }
            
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
