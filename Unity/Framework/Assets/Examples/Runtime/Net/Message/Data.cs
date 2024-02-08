using Examples.StateSync;

namespace Examples
{
    public class PlayerData
    {
        public int id;
        public string name;
        public int exp;
    }

    public struct UnitData
    {
        public int id;
        public string name;
    }

    public struct UnitInfo
    {
        public UnitData data;
        public UnitState state;
    }
}