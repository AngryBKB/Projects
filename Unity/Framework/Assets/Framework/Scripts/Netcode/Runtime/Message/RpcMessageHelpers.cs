using System.Collections.Generic;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    //il post will make this `protected`
    internal static class RpcMessageHelpers
    {
        public delegate void RpcReceiveHandler(NetworkBehaviour target, BufferReader reader, NetworkConnection connection);

        private static readonly Dictionary<uint, Dictionary<uint, RpcReceiveHandler>> rpcHandlers = new Dictionary<uint, Dictionary<uint, RpcReceiveHandler>>();
        
        public static void HandleRpc(NetworkManager networkManager, NetworkConnection connection, uint networkObjectId, byte networkBehaviourId, uint methodId, BufferReader bufferReader, RpcType rpcType)
        {
            if (networkManager.spawnManager.FindExistNetworkObject(networkObjectId, out var networkObject))
            {
                if (networkObject.TryGetNetworkBehaviour(networkBehaviourId, out var networkBehaviour))
                {
                    if (TryGetRpcHandler(networkBehaviour, methodId, out var handler))
                    {
                        handler.Invoke(networkBehaviour, bufferReader, connection);
                    }
                    else
                    {
                        Log.Error($"can not find Method for {rpcType} rpc, MethodId:{methodId}", networkBehaviour);
                    }
                }
                else
                {
                    Log.Error($"can not find NetworkBehaviour for {rpcType} rpc, NetworkBehaviourId:{networkBehaviourId}, MethodId:{methodId}", networkObject);
                }
            }
            else
            {
                Log.ErrorFormat("can not find NetworkObject for {0} rpc, NetworkObjectId:{1}, NetworkBehaviourId:{2}, MethodId:{3}", rpcType, networkObjectId, networkBehaviourId, methodId);
            }
        }

        public static void RegisterRpcReceiveHandler(NetworkBehaviour networkBehaviour, uint methodId, RpcReceiveHandler handler)
        {
            var hash = networkBehaviour.GetHash();
            if (!rpcHandlers.TryGetValue(hash, out var handlers))
            {
                handlers = new Dictionary<uint, RpcReceiveHandler>();
                rpcHandlers.Add(hash, handlers);
            }

            if (handlers.ContainsKey(methodId))
            {
                Log.Error($"already exist method:{methodId}", networkBehaviour);
                return;
            }

            handlers.Add(methodId, handler);
        }

        private static bool TryGetRpcHandler(NetworkBehaviour networkBehaviour, uint methodId, out RpcReceiveHandler handler)
        {
            var hash = networkBehaviour.GetHash();
            if (rpcHandlers.TryGetValue(hash, out var handlers))
            {
                if (handlers.TryGetValue(methodId, out handler))
                {
                    return true;
                }
            }

            handler = null;
            return false;
        }
    }
}