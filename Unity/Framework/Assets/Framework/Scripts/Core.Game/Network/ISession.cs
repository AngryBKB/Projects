using System;
using System.Threading.Tasks;

namespace Framework.Core.Game
{
    public interface ISession
    {
        event Action onConnect;
        event Action onDisconnect;
        event Action<IResponse> onResponse;
        event Action onDispose;

        void Call(IRequest request, Action<IResponse> action);

        Task<IResponse> Call(IRequest request);

        void Send(IMessage message);

        void Reply(IResponse response);
        void ForceUpdate();

        void Close();
    }
}