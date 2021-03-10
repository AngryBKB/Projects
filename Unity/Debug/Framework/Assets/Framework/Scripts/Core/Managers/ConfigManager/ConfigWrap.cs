using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Core
{
    internal class ConfigWrap : IDisposable
    {
        private Type type;
        private BinaryBuffer buffer;
        private readonly Dictionary<int, int> idPosMaps = new Dictionary<int, int>();
        private readonly Dictionary<int, Config> configs = new Dictionary<int, Config>();
        
        public int Count
        {
            get { return configs.Count; }
        }

        public ConfigWrap(Type type, BinaryBuffer buffer)
        {
            this.type = type;
            this.buffer = buffer;
            ParseIDPos();
        }

        private void ParseIDPos()
        {
            var count = buffer.ReadInt();
            for (var i = 0; i < count; i++)
            {
                var id = buffer.ReadInt();
                var pos = buffer.ReadInt();
                if (!idPosMaps.ContainsKey(id))
                {
                    idPosMaps.Add(id, pos);
                }
                else
                {
                    Debug.LogWarning($"[Config Wrap:ParseIDPos] already exist same config({id}) in {type}");
                }
            }
        }

        public Config GetConfigByID(int id)
        {
            if (!configs.TryGetValue(id, out var config))
            {
                if (!idPosMaps.TryGetValue(id, out var pos))
                {
                    Debug.LogWarning($"[Config Wrap:GetConfigByID] not exist config for {id} in {type}");
                    return null;
                }

                buffer.position = pos;
                config = Activator.CreateInstance(type, id, buffer) as Config;
                if (config != null)
                {
                    configs.Add(id, config);
                }
                else
                {
                    Debug.LogWarning($"[Config Wrap:GetConfigByID]: create config({type}) failed!");
                }
            }

            return config;
        }

        public Config[] GetConfigs()
        {
            foreach (var idPos in idPosMaps.Where(idPos => !configs.ContainsKey(idPos.Key)))
            {
                buffer.position = idPos.Value;
                if (Activator.CreateInstance(type, idPos.Key, buffer) is Config config)
                {
                    configs.Add(idPos.Key, config);
                }
                else
                {
                    Debug.LogWarning($"[Config Wrap:GetConfigs]: create config({type}) failed!");
                }
            }

            return configs.Values.ToArray();
        }

        public void Dispose()
        {
            buffer.position = 0;

            type = null;
            buffer = null;
            idPosMaps.Clear();
            configs.Clear();
        }
    }
}