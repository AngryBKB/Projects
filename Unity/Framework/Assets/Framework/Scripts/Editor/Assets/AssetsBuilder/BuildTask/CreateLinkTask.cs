using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Framework.Core;
using Framework.Pool;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class CreateLinkTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            if (context.assetSettings.buildPipeline == BuildPipeline.Builtin)
            {
                var allTypes = new Dictionary<Assembly, HashSet<Type>>(32);

                var buildBundleInfos = context.buildBundleInfos;
                var gameObjectType = typeof(GameObject);
                var components = ListPool<Component>.Get();
                foreach (var info in buildBundleInfos.Values)
                {
                    var assetInfos = info.assetInfos;
                    var count = assetInfos.Count;
                    for (var i = 0; i < count; i++)
                    {
                        var assetInfo = assetInfos[i];
                        if (assetInfo.assetType != gameObjectType)
                        {
                            continue;
                        }

                        var go = (GameObject) AssetDatabase.LoadMainAssetAtPath(assetInfo.assetPath);
                        go.GetComponentsInChildren(true, components);

                        foreach (var component in components)
                        {
                            var type = component.GetType();
                            var assembly = type.Assembly;
                            if (!allTypes.TryGetValue(assembly, out var types))
                            {
                                types = new HashSet<Type>();
                                allTypes.Add(assembly, types);
                            }

                            types.Add(type);
                        }

                        components.Clear();
                    }
                }

                ListPool<Component>.Release(components);

                var builder = new StringBuilder(1024);
                builder.AppendLine("<linker>");

                foreach (var allType in allTypes)
                {
                    builder.Append("\t<assembly fullname=\"");
                    builder.Append(allType.Key.FullName);
                    builder.Append("\">\n");

                    foreach (var type in allType.Value)
                    {
                        builder.Append("\t\t<type fullname=\"");
                        builder.Append(type.FullName);
                        builder.Append("\" preserve=\"all\" />\n");
                    }

                    builder.AppendLine("\t</assembly>");
                }

                builder.AppendLine("</linker>");

                IOUtility.WriteAllText(PathUtility.Combine(context.buildPipelinePath, AssetSettings.AssetsLinkXmlFile), builder.ToString());
            }
            
            var sourceLinkXmlPath = PathUtility.Combine(context.buildPipelinePath, AssetSettings.AssetsLinkXmlFile);
            var destLinkXmlPath = PathUtility.Combine(context.buildOutputPath, AssetSettings.AssetsLinkXmlFile);
            IOUtility.CopyFile(sourceLinkXmlPath, destLinkXmlPath);
        }
    }
}