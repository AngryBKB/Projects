namespace Framework.Core.Game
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