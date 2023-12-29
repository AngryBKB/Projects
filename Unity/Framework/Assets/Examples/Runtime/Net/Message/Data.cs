namespace Examples
{
    public class PlayerData
    {
        public string account;
        public string password;
        public int id;
        public string name;
        public int exp;
    }

    public struct TranformData
    {
        public float[] position;
        public float rotation;
    }

    public class UnitData
    {
        public int id;
        public string name;
        public TranformData tranform;
    }
}