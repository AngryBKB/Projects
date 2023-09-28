using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public sealed class ConfigManager : Manager
    {
        private Dictionary<string, BinaryBuffer> configBuffers;// = new Dictionary<string, BinaryBuffer>();
        private Dictionary<Type, ConfigContainer> configContainers;// = new Dictionary<Type, ConfigContainer>();

        public override IEnumerator Entry()
        {
            //yield return base.Entry();
            var asset = GameEntry.assets.LoadAsset("ConfigBytes/ConfigRecorder.bytes", typeof(TextAsset));
            yield return asset;

            var recorder = new BinaryBuffer(asset.textAsset.bytes);
            recorder.Read(out int count);
            
            var assets = new Asset[count];
            configBuffers = new Dictionary<string, BinaryBuffer>(count);
            configContainers = new Dictionary<Type, ConfigContainer>();
            
            for (var i = 0; i < count; i++)
            {
                var configName = recorder.ReadString();
                assets[i] = GameEntry.assets.LoadAsset($"ConfigBytes/{configName}.bytes", typeof(TextAsset));
            }

            recorder.SetPosition(sizeof(int));
            foreach (var a in assets)
            {
                yield return a;
                var configName = recorder.ReadString();
                if (!configBuffers.ContainsKey(configName))
                {
                    var buffer = new BinaryBuffer(a.textAsset.bytes);
                    configBuffers.Add(configName, buffer);
                }
                else
                {
                    Log.Warning($"already exist same config({configName})");
                }
                
                a.Release();
            }

            asset.Release();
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
                    Log.Error($"not exist config for {type} {id}");
                    return null;
                }

                if (!configBuffers.TryGetValue(typeName, out var buffer))
                {
                    Log.Error($"not exist config for {typeName} {id}");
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
                    Log.Error($"not exist config for {type}");
                    return null;
                }
                
                if (!configBuffers.TryGetValue(fullName, out var buffer))
                {
                    Log.Error($"not exist config for {fullName}");
                    return null;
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

        public override void Dispose()
        {
            configBuffers = null;
            configContainers = null;
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            if (configBuffers == null || configContainers == null)
            {
                return "";
            }
            
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Config Manager:");
            builder.AppendLine($"Configs({configBuffers.Count}):");
            foreach (var namePos in configBuffers)
            {
                builder.AppendLine($"name:{namePos.Key}   length:{namePos.Value.GetCount()}");
            }

            builder.AppendLine($"\nConfigContainers({configContainers.Count}):");
            foreach (var container in configContainers)
            {
                builder.AppendLine($"type:{container.Key}   count:{container.Value.count}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}
