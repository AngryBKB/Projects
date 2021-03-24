namespace Framework.Battle
{
    public class ModifiedProperty
    {
        public readonly uint property;
        public readonly float value;

        public ModifiedProperty(uint property, float value)
        {
            this.property = property;
            this.value = value;
        }
    }
}