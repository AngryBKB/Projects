using System;
using UnityEngine;
using System.Collections.Generic;

namespace Framework.Core
{
    public sealed class ConfigManager : Manager<ConfigManager>
    {
        private readonly Dictionary<string, BinaryBuffer> configBuffers = new Dictionary<string, BinaryBuffer>();
        private readonly Dictionary<Type, ConfigWrap> configWraps = new Dictionary<Type, ConfigWrap>();

        private ConfigManager()
        {
        }

        public override void Start()
        {
            var asset = Assets.LoadAsset("ConfigBytes/ConfigRecorder", false);
            ParseConfig(asset.textAsset.bytes);
            asset.Release();
        }

        private void ParseConfig(byte[] bytes)
        {
            var recorder = new BinaryBuffer(bytes);
            while (recorder.CanRead())
            {
                var name = recorder.ReadString();
                if (!configBuffers.ContainsKey(name))
                {
                    var asset = Assets.LoadAsset($"ConfigBytes/{name}", false);
                    var buffer = new BinaryBuffer(asset.textAsset.bytes);
                    configBuffers.Add(name, buffer);

                    asset.Release();
                }
                else
                {
                    Debug.LogWarning($"[Config Manager:ParseConfig] already exist same config({name})");
                }
            }
        }

        public T GetConfigByID<T>(int id) where T : Config
        {
            var type = typeof(T);
            if (!configWraps.TryGetValue(type, out var configWrap))
            {
                if (!configBuffers.TryGetValue(type.Name, out var buffer))
                {
                    Debug.LogWarning($"[Config Manager:GeConfigByID] not exist config for {type.Name}");
                    return null;
                }

                configWrap = PoolManager.Instance.GetClass<ConfigWrap>(type, buffer);
                configWraps.Add(type, configWrap);
            }

            return configWrap.GetConfigByID(id) as T;
        }

        public T[] GetConfigs<T>() where T : Config
        {
            var type = typeof(T);
            if (!configWraps.TryGetValue(type, out var configWrap))
            {
                if (!configBuffers.TryGetValue(type.Name, out var buffer))
                {
                    Debug.LogWarning($"[Config Manager:GetConfigs] not exist config for {type.Name}");
                    return null;
                }

                configWrap = PoolManager.Instance.GetClass<ConfigWrap>(type, buffer);
                configWraps.Add(type, configWrap);
            }

            var res = configWrap.GetConfigs();
            return Array.ConvertAll(res, config => config as T);
        }

        public void UnloadConfig<T>() where T : Config
        {
            var type = typeof(T);
            if (configWraps.TryGetValue(type, out var configWrap))
            {
                configWraps.Remove(type);
                PoolManager.Instance.ReleaseClass(configWrap);
            }
        }

        public override void Dispose()
        {
            //PoolManager.Instance.ReleaseAllClass<ConfigWrap>();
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
