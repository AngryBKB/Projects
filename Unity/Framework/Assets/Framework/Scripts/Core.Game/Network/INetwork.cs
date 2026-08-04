using System.Net;
using Framework.Network;

namespace Framework.Core.Game
{
    public interface INetwork
    {
        void Setup(NetworkProtocol protocol);
        ISession Connect(IPEndPoint point);
        public void Update(float deltaTime);
        public void Close();
#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder);
#endif
    }
}