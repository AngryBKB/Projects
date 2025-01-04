using System.Net;

namespace Framework.Core.Game
{
    public interface INetwork
    {
        void Setup(NetworkProtocol protocol);
        ISession Connect(IPEndPoint point);
        public void Update(float deltaTime);
        public void Close();
    }
}