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
        private bool enableHorizonCull = true;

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
        private readonly List<HorizonCandidate> horizonCandidates = new List<HorizonCandidate>();
        private const int HorizonBinCount = 360;
        private readonly float[] horizonBins = new float[HorizonBinCount];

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
                horizonCandidates.Clear();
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

                // 视锥通过的 Patch 再按地平线从近到远剔一次，结果写入 renderPatches。
                HorizonCull();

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
            var halfPatchSize = patchSize * 0.5f;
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

                    // 地平线用真实占地和 min/max，不用视锥那层外扩。
                    var candidate = new HorizonCandidate();
                    candidate.patch = renderPatch;
                    candidate.minX = patchPosition.x - halfPatchSize;
                    candidate.maxX = patchPosition.x + halfPatchSize;
                    candidate.minZ = patchPosition.y - halfPatchSize;
                    candidate.maxZ = patchPosition.y + halfPatchSize;
                    candidate.minHeight = minHeight;
                    candidate.maxHeight = maxHeight;
                    candidate.bounds = bounds;
                    horizonCandidates.Add(candidate);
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

        private void HorizonCull()
        {
            if (!enableHorizonCull)
            {
                for (var i = 0; i < horizonCandidates.Count; i++)
                {
                    var candidate = horizonCandidates[i];
                    boundsList.Add(new CBound(candidate.bounds, false));
                    renderPatches.Add(candidate.patch);
                }

                return;
            }

            // 地平线初始为 -90°，表示还没有任何地形挡住视线。
            for (var i = 0; i < HorizonBinCount; i++)
            {
                horizonBins[i] = -Mathf.PI * 0.5f;
            }

            var cameraPosition = cameraTransform.position;
            var cameraXZ = new Vector2(cameraPosition.x, cameraPosition.z);
            for (var i = 0; i < horizonCandidates.Count; i++)
            {
                var candidate = horizonCandidates[i];
                // 用到包围盒最近点的水平距离，保证从近到远更新地平线。
                candidate.nearDistance = ClosestHorizontalDistance(cameraXZ, candidate.minX, candidate.maxX, candidate.minZ, candidate.maxZ);
                horizonCandidates[i] = candidate;
            }

            horizonCandidates.Sort(CompareHorizonCandidate);

            for (var i = 0; i < horizonCandidates.Count; i++)
            {
                var candidate = horizonCandidates[i];
                // 最高点按最近边估算：这个仰角仍低于地平线，整块都看不见。
                var thetaTop = ElevationAngle(candidate.maxHeight, cameraPosition.y, candidate.nearDistance);
                // 最低高度才是这块一定能挡住的高度，用来抬高地平线，避免误剔后面的山。
                var thetaBlock = ElevationAngle(candidate.minHeight, cameraPosition.y, candidate.nearDistance);
                GetAzimuthSpan(cameraXZ, candidate.minX, candidate.maxX, candidate.minZ, candidate.maxZ, out var angleStart, out var sweep);

                if (IsBelowHorizon(angleStart, sweep, thetaTop))
                {
                    boundsList.Add(new CBound(candidate.bounds, true));
                    continue;
                }

                RaiseHorizon(angleStart, sweep, thetaBlock);
                boundsList.Add(new CBound(candidate.bounds, false));
                renderPatches.Add(candidate.patch);
            }
        }

        private static int CompareHorizonCandidate(HorizonCandidate a, HorizonCandidate b)
        {
            return a.nearDistance.CompareTo(b.nearDistance);
        }

        // 水平距离为 0 时相机就在这块正上方，用一个很小的距离避免除零，仰角会接近 ±90°。
        private static float ElevationAngle(float height, float cameraY, float distance)
        {
            return Mathf.Atan2(height - cameraY, Mathf.Max(distance, 0.001f));
        }

        private static float ClosestHorizontalDistance(Vector2 camera, float minX, float maxX, float minZ, float maxZ)
        {
            var x = Mathf.Clamp(camera.x, minX, maxX);
            var z = Mathf.Clamp(camera.y, minZ, maxZ);
            var dx = camera.x - x;
            var dz = camera.y - z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        // 相机看向这块占地时覆盖的水平角范围。人在块内则占满 360°。
        private static void GetAzimuthSpan(Vector2 camera, float minX, float maxX, float minZ, float maxZ, out float angleStart, out float sweep)
        {
            if (camera.x >= minX && camera.x <= maxX && camera.y >= minZ && camera.y <= maxZ)
            {
                angleStart = -Mathf.PI;
                sweep = Mathf.PI * 2f;
                return;
            }

            var a = Mathf.Atan2(minZ - camera.y, minX - camera.x);
            var b = Mathf.Atan2(minZ - camera.y, maxX - camera.x);
            var c = Mathf.Atan2(maxZ - camera.y, minX - camera.x);
            var d = Mathf.Atan2(maxZ - camera.y, maxX - camera.x);
            Sort4(ref a, ref b, ref c, ref d);

            // 四个角中间最大的空隙是没被这块挡住的方向，剩下的弧才是它覆盖的方位。
            var maxGap = a + Mathf.PI * 2f - d;
            angleStart = a;
            var gap = b - a;
            if (gap > maxGap)
            {
                maxGap = gap;
                angleStart = b;
            }

            gap = c - b;
            if (gap > maxGap)
            {
                maxGap = gap;
                angleStart = c;
            }

            gap = d - c;
            if (gap > maxGap)
            {
                maxGap = gap;
                angleStart = d;
            }

            sweep = Mathf.PI * 2f - maxGap;
        }

        private static void Sort4(ref float a, ref float b, ref float c, ref float d)
        {
            Sort2(ref a, ref b);
            Sort2(ref c, ref d);
            Sort2(ref a, ref c);
            Sort2(ref b, ref d);
            Sort2(ref b, ref c);
        }

        private static void Sort2(ref float x, ref float y)
        {
            if (x > y)
            {
                var t = x;
                x = y;
                y = t;
            }
        }

        private bool IsBelowHorizon(float angleStart, float sweep, float thetaTop)
        {
            var binStart = AngleToBin(angleStart);
            var binCount = Mathf.CeilToInt(sweep / (Mathf.PI * 2f) * HorizonBinCount);
            binCount = Mathf.Clamp(binCount, 1, HorizonBinCount);
            for (var i = 0; i < binCount; i++)
            {
                var bin = (binStart + i) % HorizonBinCount;
                // 有一个方向的地平线还没挡住最高点，这块就还能看见。
                if (horizonBins[bin] <= thetaTop)
                {
                    return false;
                }
            }

            return true;
        }

        private void RaiseHorizon(float angleStart, float sweep, float thetaBlock)
        {
            var binStart = AngleToBin(angleStart);
            var binCount = Mathf.CeilToInt(sweep / (Mathf.PI * 2f) * HorizonBinCount);
            binCount = Mathf.Clamp(binCount, 1, HorizonBinCount);
            for (var i = 0; i < binCount; i++)
            {
                var bin = (binStart + i) % HorizonBinCount;
                if (horizonBins[bin] < thetaBlock)
                {
                    horizonBins[bin] = thetaBlock;
                }
            }
        }

        private static int AngleToBin(float angle)
        {
            var normalized = (angle + Mathf.PI) / (Mathf.PI * 2f);
            var bin = Mathf.FloorToInt(normalized * HorizonBinCount);
            if (bin < 0)
            {
                return 0;
            }

            if (bin >= HorizonBinCount)
            {
                return HorizonBinCount - 1;
            }

            return bin;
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

            if (gpuTerrain != null)
            {
                gpuTerrain.gameObject.SetActive(useComputeShader);
            }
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

        private struct HorizonCandidate
        {
            public RenderPatch patch;
            public Bounds bounds;
            public float minX;
            public float maxX;
            public float minZ;
            public float maxZ;
            public float minHeight;
            public float maxHeight;
            public float nearDistance;
        }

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
