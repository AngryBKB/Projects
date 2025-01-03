namespace Framework.Core.Game
{
    public abstract class ReusableClass : IReusable
    {
        public bool inUse { get; private set; }

        public IPool pool { get; private set; }

        public void Init(IPool inPool)
        {
            pool = inPool;
        }

        public void Spawn(params object[] args)
        {
            inUse = true;
            OnSpawn(args);
        }

        protected virtual void OnSpawn(params object[] args)
        {
        }

        public void Unspawn()
        {
            OnUnspawn();
            inUse = false;
        }

        protected virtual void OnUnspawn()
        {
        }
    }
}