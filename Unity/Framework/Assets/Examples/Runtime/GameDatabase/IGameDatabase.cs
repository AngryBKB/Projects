using System.Threading.Tasks;

namespace Examples
{
    public interface IGameDatabase
    {
        void BeforePullData();
        Task PullData();
        void AfterPullData();

        void BeforeClearData();
        void ClearData();
        void AfterClearData();

        void Dispose();
    }
}