using Framework.Core;

namespace Framework.Battle
{
    public class ModifierConfig : Config
    {
        public readonly string name;
        public readonly uint[] attributes;
        public readonly float[][] attributeValues;
        public readonly uint[] states;
        public readonly bool isDebuff;
        public readonly bool isHidden;
        public readonly bool isCover;
        public readonly bool removeOnDeath;
        
        public ModifierConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out name);
            buffer.Read(out attributes);
            buffer.Read(out attributeValues);
            buffer.Read(out states);
            buffer.Read(out isDebuff);
            buffer.Read(out isHidden);
            buffer.Read(out isCover);
            buffer.Read(out removeOnDeath);
        }
    }
}