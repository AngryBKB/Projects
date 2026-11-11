using System.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public abstract class GameDatabase<T> : Singleton<T>, IGameDatabase where T : GameDatabase<T>
    {
        public new static T Instance
        {
            get
            {
                return instance;
            }
            internal set
            {
                instance = value;
            }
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

        public virtual void BeforeClearData()
        {
            
        }

        public virtual void ClearData()
        {
            
        }

        public virtual void AfterClearData()
        {
            
        }
    }
}