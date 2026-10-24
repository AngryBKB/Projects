using System;
using System.Collections.Generic;
using Framework.Initialize;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Framework.Netcode
{
    internal static class NetworkUpdateLoop
    {
        private static readonly Dictionary<NetworkUpdateStage, List<INetworkUpdateSystem>> updateSystems = new Dictionary<NetworkUpdateStage, List<INetworkUpdateSystem>>();
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        [ModuleInitialize]
        public static void Initialize()
        {
            updateSystems.Clear();
            UnregisterLoopSystems();
            RegisterLoopSystems();
        }
        
        public static void RegisterAllNetworkUpdates(this INetworkUpdateSystem networkUpdateSystem)
        {
            foreach (NetworkUpdateStage updateStage in Enum.GetValues(typeof(NetworkUpdateStage)))
            {
                RegisterNetworkUpdate(networkUpdateSystem, updateStage);
            }
        }

        public static void RegisterNetworkUpdate(this INetworkUpdateSystem networkUpdateSystem, NetworkUpdateStage updateStage)
        {
            UnregisterNetworkUpdate(networkUpdateSystem, updateStage);
            if (!updateSystems.TryGetValue(updateStage, out var systems))
            {
                systems = new List<INetworkUpdateSystem>();
                updateSystems.Add(updateStage, systems);
            }
            
            systems.Add(networkUpdateSystem);
        }

        public static void UnregisterNetworkUpdate(this INetworkUpdateSystem networkUpdateSystem, NetworkUpdateStage updateStage)
        {
            if (updateSystems.TryGetValue(updateStage, out var systems))
            {
                systems.Remove(networkUpdateSystem);
            }
        }

        public static void UnregisterAllNetworkUpdates(this INetworkUpdateSystem networkUpdateSystem)
        {
            foreach (NetworkUpdateStage updateStage in Enum.GetValues(typeof(NetworkUpdateStage)))
            {
                UnregisterNetworkUpdate(networkUpdateSystem, updateStage);
            }
        }

        private static void RegisterLoopSystems()
        {
            var playerLoopSystem = PlayerLoop.GetCurrentPlayerLoop();

            var count = playerLoopSystem.subSystemList.Length;
            for (var i = 0; i < count; i++)
            {
                ref var currentSystem = ref playerLoopSystem.subSystemList[i];
                if (currentSystem.type == typeof(Initialization))
                {
                    TryAddLoopSystem(ref currentSystem, NetworkInitialization.CreateLoopSystem(), null, LoopSystemPosition.After);
                }
                else if (currentSystem.type == typeof(EarlyUpdate))
                {
                    TryAddLoopSystem(ref currentSystem, NetworkEarlyUpdate.CreateLoopSystem(), typeof(EarlyUpdate.ScriptRunDelayedStartupFrame), LoopSystemPosition.Before);
                }
                else if (currentSystem.type == typeof(FixedUpdate))
                {
                    TryAddLoopSystem(ref currentSystem, NetworkFixedUpdate.CreateLoopSystem(), typeof(FixedUpdate.ScriptRunBehaviourFixedUpdate), LoopSystemPosition.Before);
                }
                else if (currentSystem.type == typeof(PreUpdate))
                {
                    TryAddLoopSystem(ref currentSystem, NetworkPreUpdate.CreateLoopSystem(), typeof(PreUpdate.PhysicsUpdate), LoopSystemPosition.Before);
                }
                else if (currentSystem.type == typeof(Update))
                {
                    TryAddLoopSystem(ref currentSystem, NetworkUpdate.CreateLoopSystem(), typeof(Update.ScriptRunBehaviourUpdate), LoopSystemPosition.Before);
                }
                else if (currentSystem.type == typeof(PreLateUpdate))
                {
                    TryAddLoopSystem(ref currentSystem, NetworkPreLateUpdate.CreateLoopSystem(), typeof(PreLateUpdate.ScriptRunBehaviourLateUpdate), LoopSystemPosition.Before);
                    TryAddLoopSystem(ref currentSystem, NetworkPostScriptLateUpdate.CreateLoopSystem(), typeof(PreLateUpdate.ScriptRunBehaviourLateUpdate), LoopSystemPosition.After);
                }
                else if (currentSystem.type == typeof(PostLateUpdate))
                {
                    TryAddLoopSystem(ref currentSystem, NetworkPostLateUpdate.CreateLoopSystem(), typeof(PostLateUpdate.PlayerSendFrameComplete), LoopSystemPosition.After);
                }
            }

            PlayerLoop.SetPlayerLoop(playerLoopSystem);
        }

        private static void TryAddLoopSystem(ref PlayerLoopSystem parentLoopSystem, PlayerLoopSystem childLoopSystem, Type anchorSystemType, LoopSystemPosition loopSystemPosition)
        {
            var systemPosition = -1;

            var count = parentLoopSystem.subSystemList.Length;
            for (var i = 0; i < count; i++)
            {
                var subSystem = parentLoopSystem.subSystemList[i];
                if (subSystem.type == anchorSystemType)
                {
                    systemPosition = loopSystemPosition == LoopSystemPosition.After ? i + 1 : i;
                    break;
                }
            }

            if (systemPosition == -1)
            {
                return;
            }

            var newSubSystemList = new PlayerLoopSystem[count + 1];

            if (systemPosition > 0)
            {
                Array.Copy(parentLoopSystem.subSystemList, newSubSystemList, systemPosition);
            }
            
            newSubSystemList[systemPosition] = childLoopSystem;

            if (systemPosition < count)
            {
               Array.Copy(parentLoopSystem.subSystemList, systemPosition, newSubSystemList, systemPosition + 1, count - systemPosition); 
            }

            parentLoopSystem.subSystemList = newSubSystemList;
        }
        
        private static void UnregisterLoopSystems()
        {
            var playerLoopSystem = PlayerLoop.GetCurrentPlayerLoop();
            
            var count = playerLoopSystem.subSystemList.Length;
            for (var i = 0; i < count; i++)
            {
                ref var currentSystem = ref playerLoopSystem.subSystemList[i];
                if (currentSystem.type == typeof(Initialization))
                {
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkInitialization));
                }
                else if (currentSystem.type == typeof(EarlyUpdate))
                {
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkEarlyUpdate));
                }
                else if (currentSystem.type == typeof(UnityEngine.PlayerLoop.FixedUpdate))
                {
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkFixedUpdate));
                }
                else if (currentSystem.type == typeof(PreUpdate))
                {
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkPreUpdate));
                }
                else if (currentSystem.type == typeof(Update))
                {
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkUpdate));
                }
                else if (currentSystem.type == typeof(PreLateUpdate))
                {
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkPreLateUpdate));
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkPostScriptLateUpdate));
                }               
                else if (currentSystem.type == typeof(PostLateUpdate))
                {
                    TryRemoveLoopSystem(ref currentSystem, typeof(NetworkPostLateUpdate));
                }
            }
            
            PlayerLoop.SetPlayerLoop(playerLoopSystem);
        }

        private static void TryRemoveLoopSystem(ref PlayerLoopSystem parentLoopSystem, Type childSystemType)
        {
            var systemPosition = -1;

            var count = parentLoopSystem.subSystemList.Length;
            for (var i = 0; i < count; i++)
            {
                var subSystem = parentLoopSystem.subSystemList[i];
                if (subSystem.type == childSystemType)
                {
                    systemPosition = i;
                    break;
                }
            }

            if (systemPosition == -1)
            {
                return;
            }
            
            var newSubSystemList = new PlayerLoopSystem[count - 1];

            if (systemPosition > 0)
            {
                Array.Copy(parentLoopSystem.subSystemList, newSubSystemList, systemPosition);
            }
            
            if (systemPosition < count)
            {
                Array.Copy(parentLoopSystem.subSystemList, systemPosition + 1, newSubSystemList, systemPosition, count - systemPosition - 1); 
            }

            parentLoopSystem.subSystemList = newSubSystemList;
        }

        private static void RunNetworkUpdateStage(NetworkUpdateStage updateStage)
        {
            if (updateSystems.TryGetValue(updateStage, out var systems))
            {
                for (var i = 0; i < systems.Count; i++)
                {
                    systems[i].NetworkUpdate(updateStage);
                }
            }
        }
        
        private struct NetworkInitialization
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem()
                {
                    type = typeof(NetworkInitialization),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.Initialization)
                };
            }
        }
        
        private struct NetworkEarlyUpdate
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem
                {
                    type = typeof(NetworkEarlyUpdate),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.EarlyUpdate)
                };
            }
        }
        
        private struct NetworkFixedUpdate
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem
                {
                    type = typeof(NetworkFixedUpdate),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.FixedUpdate)
                };
            }
        }
        
        private struct NetworkPreUpdate
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem()
                {
                    type = typeof(NetworkPreUpdate),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.PreUpdate)
                };
            }
        }
        
        private struct NetworkUpdate
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem
                {
                    type = typeof(NetworkUpdate),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.Update)
                };
            }
        }
        
        private struct NetworkPreLateUpdate
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem
                {
                    type = typeof(NetworkPreLateUpdate),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.PreLateUpdate)
                };
            }
        }

        private struct NetworkPostScriptLateUpdate
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem
                {
                    type = typeof(NetworkPostScriptLateUpdate),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.PostScriptLateUpdate)
                };
            }
        }

        private struct NetworkPostLateUpdate
        {
            public static PlayerLoopSystem CreateLoopSystem()
            {
                return new PlayerLoopSystem
                {
                    type = typeof(NetworkPostLateUpdate),
                    updateDelegate = () => RunNetworkUpdateStage(NetworkUpdateStage.PostLateUpdate)
                };
            }
        }
        
        private enum LoopSystemPosition
        {
            After,
            Before
        }
    }
}