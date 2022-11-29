using System;
using System.Collections;
using System.Collections.Generic;

namespace Framework.Core
{
    public sealed class ConfigManager : Manager
    {
        private Dictionary<string, BinaryBuffer> configBuffers;// = new Dictionary<string, BinaryBuffer>();
        private Dictionary<Type, ConfigWrap> configWraps;// = new Dictionary<Type, ConfigWrap>();

        public override IEnumerator Entry()
        {
            //yield return base.Entry();
            var asset = GameEntry.assets.LoadAsset("ConfigBytes/ConfigRecorder.bytes");
            yield return asset;

            var recorder = new BinaryBuffer(asset.textAsset.bytes);
            recorder.Read(out int count);
            
            var assets = new Asset[count];
            configBuffers = new Dictionary<string, BinaryBuffer>(count);
            configWraps = new Dictionary<Type, ConfigWrap>();
            
            for (var i = 0; i < count; i++)
            {
                var configName = recorder.ReadString();
                assets[i] = GameEntry.assets.LoadAsset($"ConfigBytes/{configName}.bytes");
            }

            recorder.position = sizeof(int);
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
            if (!configWraps.TryGetValue(type, out var configWrap))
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
                    Log.Error($"not exist config for {type}");
                    return null;
                }
                
                if (!configBuffers.TryGetValue(fullName, out var buffer))
                {
                    Log.Error($"not exist config for {fullName}");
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
            configBuffers = null;
            configWraps = null;
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            if (configBuffers == null || configWraps == null)
            {
                return "";
            }
            
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("[Config Manager]--------------------------------------------");
            builder.AppendLine($"Configs({configBuffers.Count}):");
            foreach (var namePos in configBuffers)
            {
                builder.AppendLine($"name:{namePos.Key}   length:{namePos.Value.count}");
            }

            builder.AppendLine($"\nConfigWraps({configWraps.Count}):");
            foreach (var wrap in configWraps)
            {
                builder.AppendLine($"type:{wrap.Key}   count:{wrap.Value.count}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}
