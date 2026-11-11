using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Logger;
using Framework.Buffers;

namespace Framework.Core.Game
{
    internal class ConfigContainer : IDisposable
    {
        private Type type;
        private BinaryBuffer buffer;
        private Dictionary<int, int> idPosMaps;// = new Dictionary<int, int>();
        private Dictionary<int, Config> configs;// = new Dictionary<int, Config>();
        
        public int parsedCount
        {
            get
            {
                if (configs != null)
                {
                    return configs.Count;
                }

                return 0;
            }
        }

        public int totalCount
        {
            get
            {
                if (idPosMaps != null)
                {
                    return idPosMaps.Count;
                }

                return 0;
            }
        }

        public ConfigContainer(Type type, BinaryBuffer buffer)
        {
            this.type = type;
            this.buffer = buffer;
            ParseIDPos();
        }

        private void ParseIDPos()
        {
            buffer.Read(out int configCount);
            idPosMaps = new Dictionary<int, int>(configCount);
            configs = new Dictionary<int, Config>();
            
            for (var i = 0; i < configCount; i++)
            {
                buffer.Read(out int id);
                buffer.Read(out int pos);
                if (!idPosMaps.ContainsKey(id))
                {
                    idPosMaps.Add(id, pos);
                }
                else
                {
                    Log.ErrorFormat("already exist same config({0}) in {1}", id, type);
                }
            }
        }

        public Config GetConfigByID(int id)
        {
            if (!configs.TryGetValue(id, out var config))
            {
                if (!idPosMaps.TryGetValue(id, out var pos))
                {
                    Log.ErrorFormat("not exist config for {0} in {1}", id, type);
                    return null;
                }

                buffer.SetPosition(pos);
                config = CreateConfig(id);
                if (config != null)
                {
                    configs.Add(id, config);
                }
            }

            return config;
        }

        public Config[] GetConfigs()
        {
            foreach (var idPos in idPosMaps)
            {
                if (!configs.ContainsKey(idPos.Key))
                {
                    buffer.SetPosition(idPos.Value);
                    var config = CreateConfig(idPos.Key);
                    if (config != null)
                    {
                        configs.Add(idPos.Key, config);
                    }
                }
            }

            return configs.Values.ToArray();
        }

        private Config CreateConfig(int id)
        {
            var config = Config.Create(type, id, buffer);
            if (config == null)
            {
                Log.ErrorFormat("create config({0}) failed!", type);
            }

            return config;
        }

        public void Dispose()
        {
            buffer.SetPosition(0);

            type = null;
            buffer = null;
            idPosMaps = null;
            configs = null;
        }
    }
}