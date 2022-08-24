namespace Framework.Core
{
    // public interface IConfig
    // {
    //     int ID { get; }
    // }

    public abstract class Config //: IConfig
    {
        public int ID { get; }

        protected Config(int id)
        {
            ID = id;
        }
    }
}