using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
            configBuffers = new Dictionary<string, BinaryBuffer>(count);
            
            for (var i = 0; i < count; i++)
            {
                recorder.Read(out string fullName);
                if (!configBuffers.ContainsKey(fullName))
                {
                    configBuffers.Add(fullName, null);
                }
                else
                {
                    Log.WarningFormat("already exist same config({0})", fullName);
                }
            }
        }

        private static string GetConfigLoadPath(string configName)
        {
            return string.Format("ConfigBytes/{0}.bytes", configName);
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

                if (!TryGetConfigBuffer(typeName, out var buffer))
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
                
                if (!TryGetConfigBuffer(fullName, out var buffer))
                {
                    Log.ErrorFormat("not exist config for {0}", fullName);
                    return Array.Empty<Config>();
                }

                container = new ConfigContainer(type, buffer);
                configContainers.Add(type, container);
            }

            return container.GetConfigs();
        }

        private bool TryGetConfigBuffer(string fullName, out BinaryBuffer buffer)
        {
            if (configBuffers.TryGetValue(fullName, out buffer))
            {
                if (buffer == null)
                {
                    var asset = Assets.current.LoadAsset<TextAsset>(GetConfigLoadPath(fullName));
                    using var assetScope = new AssetScope(asset);

                    var textAsset = asset.textAsset;
                    if (textAsset != null)
                    {
                        buffer = new BinaryBuffer(textAsset.bytes);
                        configBuffers[fullName] = buffer;
                    }
                    else
                    {
                        configBuffers.Remove(fullName);
                        Log.ErrorFormat("load config({0}) failed", fullName);
                        return false;
                    }
                }

                return true;
            }

            return false;
        }
        
        public void Unload<T>() where T : Config
        {
            var type = typeof(T);
            if (configContainers.TryGetValue(type, out var container))
            {
                container.Dispose();
                configContainers.Remove(type);
                
                var fullName = type.FullName;
                if (!string.IsNullOrEmpty(fullName) && configBuffers.TryGetValue(fullName, out var buffer))
                {
                    if (buffer != null)
                    {
                        buffer.Dispose();
                        configBuffers[fullName] = null;
                    }
                }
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
                    if (buffer != null)
                    {
                        buffer.Dispose();
                    }
                }

                configBuffers = null;
            }
        }

#if UNITY_EDITOR
        public void LoadAllConfigBuffersTest()
        {
            if (configBuffers == null)
            {
                return;
            }
            
            var keys = configBuffers.Keys.ToArray();
            foreach (var key in keys)
            {
                TryGetConfigBuffer(key, out _);
            }
        }
        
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
                builder.AppendFormat("name:{0}   length:{1}\n", namePos.Key, namePos.Value == null ? 0 :namePos.Value.GetCount());
            }

            builder.AppendFormat("\nConfigContainers({0}):\n", configContainers.Count);
            foreach (var container in configContainers)
            {
                builder.AppendFormat("type:{0}   parsedCount:{1}\n   totalCount:{2}", container.Key, container.Value.parsedCount, container.Value.totalCount);
            }
        }
#endif
    }
}
