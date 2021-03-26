using Framework.Core;

namespace Framework.Battle
{
    public class ModifierConfig : Config
    {
        public readonly string name;
        public readonly uint[] attributes;
        public readonly bool isDebuff;
        public readonly bool isHidden;
        public readonly bool removeOnDeath;
        public readonly bool destroyOnExpire;
        
        public ModifierConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out name);
            buffer.Read(out attributes);
            buffer.Read(out isDebuff);
            buffer.Read(out isHidden);
            buffer.Read(out removeOnDeath);
            buffer.Read(out destroyOnExpire);
        }
    }
}