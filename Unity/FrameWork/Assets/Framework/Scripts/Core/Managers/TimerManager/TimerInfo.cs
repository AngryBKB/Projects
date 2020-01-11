namespace Framework.Core {
    internal class TimerInfo : ReusableClass {
        public int id {
            //get { return action?.GetHashCode() ?? 0; }
            get;
            private set;
        }

        public Callback action { get; private set; }
    
        public float delay { get; private set; }
    
        public float rate { get; private set; }
    
        public bool repeat { get; private set; }

        private float sustainTime;
        private bool actionDelayed;

        private TimerInfo() {
        
        }

        public bool Update(float deltaTime) {
            sustainTime += deltaTime;
            if (!actionDelayed) {
                if (sustainTime > delay) {
                    action();
                    sustainTime = 0;
                    actionDelayed = true;
                    return repeat;
                }
            }
            else {
                if (sustainTime > rate) {
                    action();
                    sustainTime = 0;
                    return repeat;
                }
            }

            return true;
        }

        protected override void OnSpawn(params object[] args) {
            action = (Callback) args[0];
            delay = (float) args[1];
            rate = (float) args[2];
            repeat = (bool) args[3];

            id = action.GetHashCode();
        
            sustainTime = 0;
            actionDelayed = false;
        }

        protected override void OnUnspawn() {
            id = -1;
            action = null;
            delay = 0;
            rate = 0;
            repeat = false;
            sustainTime = 0;
            actionDelayed = false;
        }

#if UNITY_EDITOR
        public override string ToString() {
            return $"name: {action.Method.Name}   delay: {delay}   rate: {rate}   repeat: {repeat}\n";
        }
#endif
    }
}