using System;

namespace Framework.Netcode
{
    [AttributeUsage(AttributeTargets.Method)]
    public class ServerRpcAttribute : Attribute
    {
        public bool requireOwnership;
    }

    [AttributeUsage(AttributeTargets.Method)]
    public class ClientRpcAttribute : Attribute
    {
        public bool sendToLocal = true;
    }
}