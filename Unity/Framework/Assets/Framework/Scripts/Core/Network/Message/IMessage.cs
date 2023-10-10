
namespace Framework.Core
{
    public interface IMessage
    {
        
    }

    public interface IRequest
    {
        int rpcId { get; set; }
    }

    public interface IResponse
    {
        int rpcId { get; set; }
        int error { get; set; }
    }
}