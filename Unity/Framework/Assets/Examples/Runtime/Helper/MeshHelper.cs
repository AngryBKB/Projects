using UnityEngine;

namespace Examples
{
    public static class MeshHelper
    {
        public static Mesh CreatePlane(float lengthGridSize, int lengthGridCount, float widthGridSize, int widthGridCount)
        {
            var vertexCountX = lengthGridCount + 1;
            var vertexCountZ = widthGridCount + 1;
            var vertices = new Vector3[vertexCountX * vertexCountZ];
            var uvs = new Vector2[vertices.Length];
            var length = lengthGridSize * lengthGridCount;
            var width = widthGridSize * widthGridCount;
            var halfLength = length * 0.5f;
            var halfWidth = width * 0.5f;
            for (var z = 0; z < vertexCountZ; z++)
            {
                for (var x = 0; x < vertexCountX; x++)
                {
                    var index = z * vertexCountX + x;
                    vertices[index] = new Vector3(-halfLength + x * lengthGridSize, 0f, -halfWidth + z * widthGridSize);
                    uvs[index] = new Vector2(x / (float)lengthGridCount, z / (float)widthGridCount);
                }
            }

            var triangles = new int[lengthGridCount * widthGridCount * 6];
            var triangleIndex = 0;
            for (var z = 0; z < widthGridCount; z++)
            {
                for (var x = 0; x < lengthGridCount; x++)
                {
                    var i = z * vertexCountX + x;
                    triangles[triangleIndex++] = i;
                    triangles[triangleIndex++] = i + vertexCountX;
                    triangles[triangleIndex++] = i + 1;
                    triangles[triangleIndex++] = i + 1;
                    triangles[triangleIndex++] = i + vertexCountX;
                    triangles[triangleIndex++] = i + vertexCountX + 1;
                }
            }

            var plane = new Mesh();
            plane.name = "Plane";
            plane.SetVertices(vertices);
            plane.SetUVs(0, uvs);
            plane.SetTriangles(triangles, 0);
            plane.bounds = new Bounds(Vector3.zero, new Vector3(length, 0f, width));
            return plane;
        }
    }
}
