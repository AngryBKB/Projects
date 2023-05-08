using UnityEngine;
using UnityEngine.AI;

namespace Platformer
{
    public static class GameHelper
    {
        public static T Instantiate<T>(T original, bool instantiateDefault = true) where T : MonoBehaviour
        {
            T t;
            if (original == null)
            {
                if (instantiateDefault)
                {
                    Debug.LogWarning("The Object you want to instantiate is null");
                    var type = typeof(T);
                    var o = new GameObject(type.Name);
                    t = o.AddComponent<T>();
                }
                else
                {
                    t = null;
                }
            }
            else
            {
                t = Object.Instantiate(original);
                var name = t.name;
                t.name = name.Substring(0, name.Length - 7);
            }

            return t;
        }

        public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays, bool instantiateDefault = true) where T : MonoBehaviour
        {
            T t;
            if (original == null)
            {
                if (instantiateDefault)
                {
                    Debug.LogWarning("The Object you want to instantiate is null");
                    var type = typeof(T);
                    var o = new GameObject(type.Name);
                    o.transform.SetParent(parent);
                    t = o.AddComponent<T>();
                }
                else
                {
                    t = null;
                }
            }
            else
            {
                t = Object.Instantiate(original, parent, worldPositionStays);
                var name = t.name;
                t.name = name.Substring(0, name.Length - 7);
            }
            
            return t;
        }
        
        public static Vector3 GetNavRandomPoint()
        {
            var navMeshData = NavMesh.CalculateTriangulation();
            if (navMeshData.indices.Length < 3)
            {
                return Vector3.zero;
            }

            int t = Random.Range(0, navMeshData.indices.Length - 3);

            Vector3 point = Vector3.Lerp(navMeshData.vertices[navMeshData.indices[t]], navMeshData.vertices[navMeshData.indices[t + 1]], Random.value);
            point = Vector3.Lerp(point, navMeshData.vertices[navMeshData.indices[t + 2]], Random.value);

            return point;
        }
    }
}