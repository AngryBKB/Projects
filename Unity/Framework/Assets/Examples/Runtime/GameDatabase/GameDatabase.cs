using System.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public abstract class GameDatabase<T> : Singleton<T>, IGameDatabase where T : GameDatabase<T>
    {
        public override void Awake()
        {
            base.Awake();
            GameDatabaseContainer.Instance.Register(this);
        }

        public virtual void BeforePullData()
        {
            
        }

        public virtual Task PullData()
        {
            return Task.CompletedTask;
        }

        public virtual void AfterPullData()
        {
            
        }

        public void BeforeClearData()
        {
            
        }

        public virtual void ClearData()
        {
            
        }

        public void AfterClearData()
        {
            
        }

        public override void Dispose()
        {
            GameDatabaseContainer.Instance.Unregister(this);
            base.Dispose();
        }
    }
}