using System;

namespace Framework.Netcode
{
    /// <summary>
    /// Call this from a client to run this function on the server.
    /// Only active in NetworkBehaviour
    /// <para>Make sure to validate input etc. It's not possible to call this from a server.</para>
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ServerRpcAttribute : Attribute
    {
        public const bool RequireOwnershipDefault = false;
        
        public bool requireOwnership = RequireOwnershipDefault;
    }

    /// <summary>
    /// The server uses a Remote Procedure Call (RPC) to run this function on clients.
    /// Only active in NetworkBehaviour
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ClientRpcAttribute : Attribute
    {
        public const bool SendToLocalDefault = true;
        public const bool SendToOwnerDefault = true;

        public bool sendToLocal = SendToLocalDefault;
        public bool sendToOwner = SendToOwnerDefault;
    }
    
    /// <summary>
    /// The server uses a Remote Procedure Call (RPC) to run this function on a specific client.
    /// Only active in NetworkBehaviour
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class TargetRpcAttribute : Attribute
    {
        public const bool SendToLocalDefault = true;
        
        public bool sendToLocal = SendToLocalDefault;
    }

    /// <summary>
    /// Use fieldName/propertyName/methodName in target to get NetworkManger, if not set, Use NetworkManager.Instance.isServer to check
    /// <para>Prints a warning if a client or in-active server tries to execute this method.</para>
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public abstract class ServerClientAttribute : Attribute
    {
        public const bool LogDefault = false;
        
        public string fieldName;
        public string propertyName;
        public string methodName;
        public bool log = LogDefault;
    }
    
    /// <summary>
    /// Only an active server will run this method.
    /// </summary>
    public class ServerAttribute : ServerClientAttribute
    {

    }
    
    /// <summary>
    /// Only an active client will run this method.
    /// </summary>
    public class ClientAttribute : ServerClientAttribute
    {

    }

    /// <summary>
    /// Only an owner client will run this method.
    /// Only active in NetworkBehaviour
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class OwnedAttribute : Attribute
    {
        public const bool LogDefault = false;
        public const bool OnlyLocalPlayerDefault = false;

        public bool log = LogDefault;
        public bool onlyLocalPlayer = OnlyLocalPlayerDefault;
    }
}