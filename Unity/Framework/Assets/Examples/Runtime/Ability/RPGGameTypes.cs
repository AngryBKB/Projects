using Framework.GameplayTags;

namespace Examples
{
    public class RPGDamageData
    {
        public GameplayTag damageTag;
        public readonly float originalDamage;
        public readonly float damageDone;
        public readonly float shieldDone;
        
        public RPGDamageData(GameplayTag damageTag = default, float originalDamage = 0, float damageDone = 0, float shieldDone = 0)
        {
            this.damageTag = damageTag;
            this.originalDamage = originalDamage;
            this.damageDone = damageDone;
            this.shieldDone = shieldDone;
        }

        public override string ToString()
        {
            return string.Format("damageTag:{0}, originalDamage:{1}, damageDone:{2}, shieldDone:{3})", damageTag, originalDamage, damageDone, shieldDone);
        }
    }
}