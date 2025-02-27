using System;

namespace Framework.Netcode
{
    /// <summary>
    /// Call this from a client to run this function on the server.
    /// <para>Make sure to validate input etc. It's not possible to call this from a server.</para>
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ServerRpcAttribute : Attribute
    {
        public bool requireOwnership;
    }

    /// <summary>
    /// The server uses a Remote Procedure Call (RPC) to run this function on clients.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ClientRpcAttribute : Attribute
    {
        public bool sendToLocal = true;
    }
    
    /// <summary>
    /// The server uses a Remote Procedure Call (RPC) to run this function on a specific client.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class TargetRpcAttribute : Attribute
    {
        public bool sendToLocal = true;
    }

    /// <summary>
    /// Use fieldName/propertyName/methodName in target to get NetworkManger, if not set, Use NetworkManager.Instance.isServer to check
    /// <para>Prints a warning if a client or in-active server tries to execute this method.</para>
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public abstract class ServerClientAttribute : Attribute
    {
        public string fieldName;
        public string propertyName;
        public string methodName;
        public bool log;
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
        public bool log;
    }
}