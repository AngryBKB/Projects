
namespace Framework.Core.Game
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

    public static class ResponseEx
    {
        public static bool IsSuccess(this IResponse response)
        {
            return response != null && response.error == 0;
        }
    }
}