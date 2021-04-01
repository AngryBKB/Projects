namespace Framework.Battle
{
    public abstract class Singleton<T> : Object where T : Singleton<T>, new()
    {
        private static T instance;

        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Create<T>();
                }

                return instance;
            }
        }

        protected override void OnAwake()
        {
            name = "Singleton";
        }

        protected override void OnDestroy()
        {
            instance = null;
        }
    }
}