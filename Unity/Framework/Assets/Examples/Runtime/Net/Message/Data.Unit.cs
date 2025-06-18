using Examples.StateSync;

namespace Examples
{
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