using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public sealed class ConfigManager : Manager
    {
        private Dictionary<string, BinaryBuffer> configBuffers;// = new Dictionary<string, BinaryBuffer>();
        private Dictionary<Type, ConfigContainer> configContainers;// = new Dictionary<Type, ConfigContainer>();

        protected internal override IEnumerator OnInit()
        {
            //yield return base.Init();
            var asset = Assets.current.LoadAssetAsync<TextAsset>("ConfigBytes/ConfigRecorder.bytes");
            using var assetScope = new AssetScope(asset);
            yield return asset;

            configContainers = new Dictionary<Type, ConfigContainer>();
            if (asset.textAsset == null)
            {
                Log.ErrorFormat("ConfigRecorder.bytes is null");
                configBuffers = new Dictionary<string, BinaryBuffer>();
                yield break;
            }
            
            using var recorder = BinaryBufferPool.Get(asset.textAsset.bytes);
            recorder.Read(out int count);
            
            var assets = new Asset[count];
            configBuffers = new Dictionary<string, BinaryBuffer>(count);
            
            for (var i = 0; i < count; i++)
            {
                recorder.Read(out string configName);
                assets[i] = Assets.current.LoadAssetAsync<TextAsset>($"ConfigBytes/{configName}.bytes");
            }

            recorder.SetPosition(sizeof(int));
            foreach (var a in assets)
            {
                yield return a;
                recorder.Read(out string configName);
                if (!configBuffers.ContainsKey(configName))
                {
                    var buffer = new BinaryBuffer(a.textAsset.bytes);
                    configBuffers.Add(configName, buffer);
                }
                else
                {
                    Log.WarningFormat("already exist same config({0})", configName);
                }
                
                a.Release();
            }
        }

        public T Get<T>(int id) where T : Config
        {
            var type = typeof(T);
            return Get(type, id) as T;
        }
        
        public Config Get(Type type, int id)
        {
            if (!configContainers.TryGetValue(type, out var container))
            {
                var typeName = type.FullName;
                if (string.IsNullOrEmpty(typeName))
                {
                    Log.ErrorFormat("not exist config for {0} {1}", type, id);
                    return null;
                }

                if (!configBuffers.TryGetValue(typeName, out var buffer))
                {
                    Log.ErrorFormat("not exist config for {0} {1}", typeName, id);
                    return null;
                }

                container = new ConfigContainer(type, buffer);
                configContainers.Add(type, container);
            }

            return container.GetConfigByID(id);
        }

        public T[] GetAll<T>() where T : Config
        {
            var configs = GetAll(typeof(T));
            return Array.ConvertAll(configs, config => config as T);
        }
        
        public Config[] GetAll(Type type)
        {
            if (!configContainers.TryGetValue(type, out var container))
            {
                var fullName = type.FullName;
                if (string.IsNullOrEmpty(fullName))
                {
                    Log.ErrorFormat("not exist config for {0}", type);
                    return Array.Empty<Config>();
                }
                
                if (!configBuffers.TryGetValue(fullName, out var buffer))
                {
                    Log.ErrorFormat("not exist config for {0}", fullName);
                    return Array.Empty<Config>();
                }

                container = new ConfigContainer(type, buffer);
                configContainers.Add(type, container);
            }

            return container.GetConfigs();
        }

        public void Unload<T>() where T : Config
        {
            var type = typeof(T);
            if (configContainers.TryGetValue(type, out var container))
            {
                container.Dispose();
                configContainers.Remove(type);
            }
        }

        protected internal override void OnDispose()
        {
            if (configContainers != null)
            {
                foreach (var container in configContainers.Values)
                {
                    container.Dispose();
                }
                
                configContainers = null;
            }
            
            if (configBuffers != null)
            {
                foreach (var buffer in configBuffers.Values)
                {
                    buffer.Dispose();
                }

                configBuffers = null;
            }
        }

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            if (configBuffers == null || configContainers == null)
            {
                return;
            }

            builder.AppendLine("Config Manager:");
            builder.AppendFormat("Configs({0}):\n", configBuffers.Count);
            foreach (var namePos in configBuffers)
            {
                builder.AppendFormat("name:{0}   length:{1}\n", namePos.Key, namePos.Value.GetCount());
            }

            builder.AppendFormat("\nConfigContainers({0}):\n", configContainers.Count);
            foreach (var container in configContainers)
            {
                builder.AppendFormat("type:{0}   count:{1}\n", container.Key, container.Value.count);
            }
        }
#endif
    }
}
