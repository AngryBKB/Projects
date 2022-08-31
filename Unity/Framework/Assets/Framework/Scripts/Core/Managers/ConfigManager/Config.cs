namespace Framework.Core
{
    public abstract class Config
    {
        public int ID { get; }

        protected Config(int id)
        {
            ID = id;
        }
    }
}