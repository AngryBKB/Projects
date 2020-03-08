using System;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Core {
        internal class ConfigWrap : ReusableClass {
            private Type type;
            private BinaryBuffer buffer;
            private readonly Dictionary<int, int> idPosMaps = new Dictionary<int, int>();
            private readonly Dictionary<int, Config> configs = new Dictionary<int, Config>();
        
#if UNITY_EDITOR
            public int Count {
                get { return configs.Count; }
            }
#endif

            private ConfigWrap() {

            }

            protected override void OnSpawn(params object[] args) {
                type = (Type) args[0];
                buffer = (BinaryBuffer) args[1];
            
                ParseIDPos();
            }

            protected override void OnUnspawn() {
                buffer.position = 0;
            
                type = null;
                buffer = null;
                idPosMaps.Clear();
                configs.Clear();
            }

            private void ParseIDPos() {
                int count = buffer.ReadInt();
                for (int i = 0; i < count; i++) {
                    int id = buffer.ReadInt();
                    int pos = buffer.ReadInt();
                    if (!idPosMaps.ContainsKey(id)) {
                        idPosMaps.Add(id, pos);
                    }
                    else {
                        Log.Warning($"[Config Wrap:ParseIDPos] already exist same config({id}) in {type}");
                    }
                }
            }

            public Config GetConfigByID(int id) {
                if (!configs.TryGetValue(id, out var config)) {
                    if (!idPosMaps.TryGetValue(id, out var pos)) {
                        Log.Warning($"[Config Wrap:GetConfigByID] not exist config for {id} in {type}");
                        return null;
                    }                    
                
                    buffer.position = pos;
                    config = Activator.CreateInstance(type, id, buffer) as Config;
                    if (config != null) {
                        configs.Add(id, config);
                    }
                    else {
                        Log.Warning($"[Config Wrap:GetConfigByID]: create config({type}) failed!");
                    }
                }

                return config;
            }

            public Config[] GetConfigs() {
                foreach (var idPos in idPosMaps) {
                    if (!configs.ContainsKey(idPos.Key)) {
                        buffer.position = idPos.Value;
                        if (Activator.CreateInstance(type, idPos.Key, buffer) is Config config) {
                            configs.Add(idPos.Key, config);
                        }
                        else {
                            Log.Warning($"[Config Wrap:GetConfigs]: create config({type}) failed!");
                        }
                    }
                }
            
                return configs.Values.ToArray();
            }
        }
}