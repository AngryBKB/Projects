using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Content;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;
using UnityEngine;

namespace Framework.Editor
{
    public class CreateBuiltInResourcesBundle : UnityEditor.Build.Pipeline.Interfaces.IBuildTask
    {
        const string UnityBuiltInExtraGuid = "0000000000000000f000000000000000";
        static readonly GUID k_BuiltInGuid = new GUID(UnityBuiltInExtraGuid);
        /// <inheritdoc />
        public int Version { get { return 1; } }

#pragma warning disable 649
        [InjectContext(ContextUsage.In)]
        IDependencyData m_DependencyData;

        [InjectContext(ContextUsage.InOut, true)]
        IBundleExplictObjectLayout m_Layout;
#pragma warning restore 649

        /// <summary>
        /// Stores the name for the built-in shaders bundle.
        /// </summary>
        public string ResourceBundleName { get; set; }

        /// <summary>
        /// Create the built-in shaders bundle.
        /// </summary>
        /// <param name="bundleName">The name of the bundle.</param>
        public CreateBuiltInResourcesBundle(string bundleName)
        {
            ResourceBundleName = bundleName;
        }

        /// <inheritdoc />
        public ReturnCode Run()
        {
            HashSet<ObjectIdentifier> buildInObjects = new HashSet<ObjectIdentifier>();
            foreach (AssetLoadInfo dependencyInfo in m_DependencyData.AssetInfo.Values)
            {
                buildInObjects.UnionWith(dependencyInfo.referencedObjects.Where(x => x.guid == k_BuiltInGuid));
            }

            foreach (SceneDependencyInfo dependencyInfo in m_DependencyData.SceneInfo.Values)
            {
                buildInObjects.UnionWith(dependencyInfo.referencedObjects.Where(x => x.guid == k_BuiltInGuid));
            }

            ObjectIdentifier[] usedSet = buildInObjects.ToArray();
            Type[] usedTypes = GetMainTypeForObjects(usedSet);

            if (m_Layout == null)
                m_Layout = new BundleExplictObjectLayout();

            Type shader = typeof(Shader);
            for (int i = 0; i < usedTypes.Length; i++)
            {
                if (usedTypes[i] == shader)
                    continue;

                m_Layout.ExplicitObjectLocation.Add(usedSet[i], ResourceBundleName);
            }

            if (m_Layout.ExplicitObjectLocation.Count == 0)
                m_Layout = null;

            return ReturnCode.Success;
        }
        
        public static Type[] GetMainTypeForObjects(IEnumerable<ObjectIdentifier> objectIds)
        {
            List<Type> results = new List<Type>();
            foreach (var objectId in objectIds)
            {
                Type[] types = ContentBuildInterface.GetTypesForObject(objectId);
                results.Add(types[0]);
            }
            
            return results.ToArray();
        }
    }
}