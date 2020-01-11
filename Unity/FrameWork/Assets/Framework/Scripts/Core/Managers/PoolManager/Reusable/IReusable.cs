namespace Framework.Core {
    public interface IReusable {
        bool isActive { get; }
    
        IPool pool { get; }

        void Init(IPool pool);
    
        void Spawn(params object[] args);
    
        void Unspawn();
    }
}