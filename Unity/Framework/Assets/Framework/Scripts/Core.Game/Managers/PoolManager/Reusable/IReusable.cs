namespace Framework.Core.Game
{
    public interface IReusable
    {
        bool inUse { get; }

        IPool pool { get; }

        void Init(IPool inPool);

        void Spawn(params object[] args);

        void Unspawn();
    }
}