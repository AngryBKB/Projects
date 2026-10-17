using Framework.Core;
using Framework.Pool;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(MeshCollider))]
    public class HeightMapCollider : MonoBehaviour
    {
        [SerializeField, Range(4, 128)]
        private int length = 32;
        
        [SerializeField]
        private Transform target;
        
        [SerializeField]
        private float updateInterval = 0.5f;

        [SerializeField]
        private Texture2D heightMap;
        
        [SerializeField]
        private Vector2 texelOffset = new Vector2(0.5f, 0.5f);

#if UNITY_EDITOR
        [SerializeField]
        private bool drawMesh;
#endif
        
        private MeshCollider meshCollider;
        private Mesh mesh;
        private float gridSize;
        private float halfGridSize;
        private float time;

        private Vector2Int? lastGrid = null;
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                if (drawMesh)
                {
                    var meshFilter = gameObject.RequireComponent<MeshFilter>();
                    var meshRenderer = gameObject.RequireComponent<MeshRenderer>();
                    meshFilter.sharedMesh = mesh;
                    meshRenderer.enabled = true;
                }
                else
                {
                    if (gameObject.TryGetComponent(out MeshRenderer meshRenderer))
                    {
                        meshRenderer.enabled = false;
                    }
                }
            }
        }
#endif

        private void Awake()
        {
            meshCollider = GetComponent<MeshCollider>();
            mesh = MeshHelper.CreatePlane(1, length, 1, length);
            gridSize = length * 0.5f;
            halfGridSize = gridSize * 0.5f;
            Tick();
        }
        
        private void OnEnable()
        {
#if UNITY_EDITOR
            OnValidate();
#endif
        }

        private void Update()
        {
            time += Time.deltaTime;
            if (time < updateInterval)
            {
                return;
            }
            
            time -= updateInterval;
            Tick();
        }

        private void Tick()
        {
            var grid = GetCurrentGrid();
            if (lastGrid != null && lastGrid == grid)
            {
                return;
            }

            lastGrid = grid;
            GenerateMesh();
        }

        private void GenerateMesh()
        {
            if (lastGrid == null)
            {
                return;
            }
            
            meshCollider.sharedMesh = null;

            var value = lastGrid.Value;
            var center = new Vector3(gridSize * value.x, 0, gridSize * value.y);
            var posX = center.x - gridSize;
            var posZ = center.z - gridSize;

            var vertices = ListPool<Vector3>.Get();
            mesh.GetVertices(vertices);
            var minHeight = float.MaxValue;
            var maxHeight = float.MinValue;
            var vertexCount = length + 1;
            for (var z = 0; z < vertexCount; z++)
            {
                for (var x = 0; x < vertexCount; x++)
                {
                    var index = z * vertexCount + x;
                    var positionX = posX + x;
                    var positionZ = posZ + z;
                    var height = SampleHeight(positionX, positionZ);
                    minHeight = Mathf.Min(minHeight, height);
                    maxHeight = Mathf.Max(maxHeight, height);
                    vertices[index] = new Vector3(positionX, height, positionZ);
                }
            }

            mesh.SetVertices(vertices);
            center.y = (minHeight + maxHeight) * 0.5f;
            mesh.bounds = new Bounds(center, new Vector3(length, maxHeight - minHeight, length));
            
            meshCollider.sharedMesh = mesh;

            ListPool<Vector3>.Release(vertices);
        }

        private Vector2Int GetCurrentGrid()
        {
            var position = target.position;
            var x = CalcGrid(position.x);
            var z = CalcGrid(position.z);
            return new Vector2Int(x, z);
        }

        private int CalcGrid(float pos)
        {
            return Mathf.CeilToInt((pos - halfGridSize) / gridSize);
        }
        
        private float SampleHeight(float x, float z)
        {
            var u = (x + 5120.5f) / 10241f - texelOffset.x / heightMap.width;
            var v = (z + 5120.5f) / 10241f - texelOffset.y / heightMap.height;
            var pixel = heightMap.GetPixelBilinear(u, v);
            return pixel.r * 2048f;
        }
    }
}