namespace Framework.Core {
    public abstract class ReusableClass : IReusable {
        public bool isActive { get; private set; }
    
        public IPool pool { get; private set; }

        public void Init(IPool p) {
            pool = p;
        }
    
        public void Spawn(params object[] args) {
            isActive = true;
            OnSpawn(args);
        }

        protected virtual void OnSpawn(params object[] args) {
        
        }

        public void Unspawn() {
            OnUnspawn();
            isActive = false;
        }

        protected virtual void OnUnspawn() {
        
        }
    }
}