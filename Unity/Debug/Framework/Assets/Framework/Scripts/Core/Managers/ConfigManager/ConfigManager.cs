using System;
using System.Collections;
using System.Collections.Generic;

namespace Framework.Core
{
    public sealed class ConfigManager : Manager
    {
        private readonly Dictionary<string, BinaryBuffer> configBuffers = new Dictionary<string, BinaryBuffer>();
        private readonly Dictionary<Type, ConfigWrap> configWraps = new Dictionary<Type, ConfigWrap>();

        public IEnumerator LoadAll()
        {
            var asset = GameEntry.resource.LoadAsset("ConfigBytes/ConfigRecorder.bytes");
            yield return asset;
            
            var recorder = new BinaryBuffer(asset.textAsset.bytes);
            while (recorder.CanRead())
            {
                var configName = recorder.ReadString();
                if (!configBuffers.ContainsKey(configName))
                {
                    var config = GameEntry.resource.LoadAsset($"ConfigBytes/{configName}.bytes");
                    yield return config;
                    var buffer = new BinaryBuffer(config.textAsset.bytes);
                    configBuffers.Add(configName, buffer);

                    config.Release();
                }
                else
                {
                    Log.Warning($"[Config Manager:ParseConfig] already exist same config({configName})");
                }
            }
            
            asset.Release();
        }

        private void ParseConfig(byte[] bytes)
        {
            
        }

        public T Get<T>(int id) where T : Config
        {
            var type = typeof(T);
            return Get(type, id) as T;
        }
        
        public Config Get(Type type, int id)
        {
            if (!configWraps.TryGetValue(type, out var configWrap))
            {
                var name = type.FullName;
                if (string.IsNullOrEmpty(name))
                {
                    Log.Warning($"[Config Manager:GeConfigByID] not exist config for {type}");
                    return null;
                }

                name = name.Replace('.', '/');
                if (!configBuffers.TryGetValue(name, out var buffer))
                {
                    Log.Warning($"[Config Manager:GeConfigByID] not exist config for {name}");
                    return null;
                }

                configWrap = new ConfigWrap(type, buffer);
                configWraps.Add(type, configWrap);
            }

            return configWrap.GetConfigByID(id);
        }

        public T[] GetAll<T>() where T : Config
        {
            var res = GetAll(typeof(T));
            return Array.ConvertAll(res, config => config as T);
        }
        
        public Config[] GetAll(Type type)
        {
            if (!configWraps.TryGetValue(type, out var configWrap))
            {
                var fullName = type.FullName;
                if (string.IsNullOrEmpty(fullName))
                {
                    Log.Warning($"[Config Manager:GetConfigs] not exist config for {type}");
                    return null;
                }
                
                fullName = fullName.Replace('.', '/');
                if (!configBuffers.TryGetValue(fullName, out var buffer))
                {
                    Log.Warning($"[Config Manager:GetConfigs] not exist config for {fullName}");
                    return null;
                }

                configWrap = new ConfigWrap(type, buffer);
                configWraps.Add(type, configWrap);
            }

            return configWrap.GetConfigs();
        }

        public void Unload<T>() where T : Config
        {
            var type = typeof(T);
            if (configWraps.TryGetValue(type, out var configWrap))
            {
                configWrap.Dispose();
                configWraps.Remove(type);
            }
        }

        public override void Dispose()
        {
            configBuffers.Clear();
            configWraps.Clear();
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Config Manager]--------------------------------------------");
            builder.AppendLine($"Configs({configBuffers.Count}):");
            foreach (var namePos in configBuffers)
            {
                builder.AppendLine($"name:{namePos.Key}   length:{namePos.Value.count}");
            }

            builder.AppendLine($"\nConfigWraps({configWraps.Count}):");
            foreach (var wrap in configWraps)
            {
                builder.AppendLine($"type:{wrap.Key}   count:{wrap.Value.Count}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}
