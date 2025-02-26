using System.Collections.Generic;
using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    // il post will make this `public`
    internal static class RpcMessageHelpers
    {
        public delegate void RpcReceiveHandler(NetworkBehaviour target, BufferReader reader, NetworkConnection connection);

        private static readonly Dictionary<uint, Dictionary<uint, RpcReceiveHandler>> rpcHandlers = new Dictionary<uint, Dictionary<uint, RpcReceiveHandler>>();
        
        public static void HandleRpc(NetworkManager networkManager, NetworkConnection connection, in RpcMetadata rpcMetadata, BufferReader bufferReader)
        {
            if (networkManager.spawnManager.FindSpawnedNetworkObject(rpcMetadata.networkObjectId, out var networkObject))
            {
                if (networkObject.TryGetNetworkBehaviour(rpcMetadata.networkBehaviourId, out var networkBehaviour))
                {
                    if (TryGetRpcHandler(networkBehaviour, rpcMetadata.methodId, out var handler))
                    {
                        handler.Invoke(networkBehaviour, bufferReader, connection);
                    }
                    else
                    {
                        Log.Error($"can not find Method for rpc, MethodId:{rpcMetadata.methodId}", networkBehaviour);
                    }
                }
                else
                {
                    Log.Error($"can not find NetworkBehaviour for rpc, NetworkBehaviourId:{rpcMetadata.networkBehaviourId}, MethodId:{rpcMetadata.methodId}", networkObject);
                }
            }
            else
            {
                Log.ErrorFormat("can not find NetworkObject for rpc, NetworkObjectId:{0}, NetworkBehaviourId:{1}, MethodId:{2}", rpcMetadata.networkObjectId, rpcMetadata.networkBehaviourId, rpcMetadata.methodId);
            }
        }

        public static void RegisterRpcReceiveHandler(NetworkBehaviour networkBehaviour, uint methodId, RpcReceiveHandler handler)
        {
            var hash = networkBehaviour.GetHash();
            if (hash == 0)
            {
                Log.Error("NetworkBehaviour's hash is zero!", networkBehaviour);
                return;
            }
            
            if (!rpcHandlers.TryGetValue(hash, out var handlers))
            {
                handlers = new Dictionary<uint, RpcReceiveHandler>();
                rpcHandlers.Add(hash, handlers);
            }

            if (handlers.ContainsKey(methodId))
            {
                //Log.Error($"already exist method:{methodId}", networkBehaviour);
                return;
            }

            handlers.Add(methodId, handler);
        }

        public static bool IsRegistered(NetworkBehaviour networkBehaviour)
        {
            var hash = networkBehaviour.GetHash();
            if (hash == 0)
            {
                Log.Error("NetworkBehaviour's hash is zero!", networkBehaviour);
                return true;
            }

            return rpcHandlers.ContainsKey(hash);
        }

        private static bool TryGetRpcHandler(NetworkBehaviour networkBehaviour, uint methodId, out RpcReceiveHandler handler)
        {
            var hash = networkBehaviour.GetHash();
            if (hash == 0)
            {
                Log.Error("NetworkBehaviour's hash is zero!", networkBehaviour);
                handler = null;
                return false;
            }
            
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