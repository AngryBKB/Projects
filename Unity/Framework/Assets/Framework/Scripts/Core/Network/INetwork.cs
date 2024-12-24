using System.Net;

namespace Framework.Core
{
    public interface INetwork
    {
        void Setup(NetworkProtocol protocol);
        ISession Connect(IPEndPoint point);
        public void Close();
    }
}