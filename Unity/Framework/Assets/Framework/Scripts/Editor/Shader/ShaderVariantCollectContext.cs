using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class ShaderVariantCollectContext
    {
        public BuildTarget buildTarget;
        public ShaderVariantSettings settings;
        public string savedScene;
        public ShaderVariantCollectStep step;
        public Camera camera;
        public List<string> materials;

        public int collectCount;
        public readonly Stopwatch stopwatch = new Stopwatch();
        public const float MaxWaitTime = 100f;
        
        public event Action collectComplete;

        private readonly List<GameObject> unusedSpheres = new List<GameObject>(100);
        private readonly List<GameObject> allSpheres = new List<GameObject>(100);

        public void CollectComplete()
        {
            collectComplete?.Invoke();
        }

        public GameObject RequireSphere()
        {
            if (unusedSpheres.Count > 0)
            {
                var last = unusedSpheres.Count - 1;
                var sphere = unusedSpheres[last];
                unusedSpheres.RemoveAt(last);
                sphere.SetActive(true);
                return sphere;
            }

            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            allSpheres.Add(s);
            return s;
        }

        public void UnuseAllSpheres()
        {
            unusedSpheres.Clear();
            foreach (var sphere in allSpheres)
            {
                sphere.SetActive(false);
                unusedSpheres.Add(sphere);
            }
        }
    }
}