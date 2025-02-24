using System;
using Framework.Netcode;

namespace Examples
{
    public class NetworkBehaviourT1<T> : NetworkBehaviour where T : unmanaged
    {
        public NetworkVariable<T> t1 = new NetworkVariable<T>(default);
    }
    
    public class NetworkBehaviourT2<T> : NetworkBehaviourT1<MyStruct4> where T : unmanaged
    {
        public NetworkVariable<T> t2 = new NetworkVariable<T>(default);
        
   
    }

    public class NetworkBehaviourInt : NetworkBehaviourT2<NetworkBehaviourInt.MyStruct3>
    {
        private void Awake()
        {
            
        }
        
        public struct MyStruct3
        {
            
        }
    }
    
    public struct MyStruct4
    {
            
    }
}