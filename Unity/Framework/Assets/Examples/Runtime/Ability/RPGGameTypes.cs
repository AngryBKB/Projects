using Framework.GameplayAbilities;
using Framework.GameplayTags;

namespace Examples
{
    public class RPGDamageData
    {
        public readonly GameplayTag damageTag;
        public readonly float originalDamage;
        public readonly float damageDone;
        public readonly float shieldDone;
        public readonly RPGDamageTo damageTo;
        
        public RPGDamageData(GameplayTag damageTag = default, float originalDamage = 0, float damageDone = 0, float shieldDone = 0, RPGDamageTo damageTo = RPGDamageTo.Self)
        {
            this.damageTag = damageTag;
            this.originalDamage = originalDamage;
            this.damageDone = damageDone;
            this.shieldDone = shieldDone;
            this.damageTo = damageTo;
        }

        public override string ToString()
        {
            return string.Format("damageTag:{0}, originalDamage:{1}, damageDone:{2}, shieldDone:{3})", damageTag, originalDamage, damageDone, shieldDone);
        }
    }

    public enum RPGDamageTo
    {
        Self,
        Target,
    }
    
    public class RPGHealthOutData
    {
        public readonly GameplayEffectModCallbackData modData;
        
        public RPGHealthOutData(GameplayEffectModCallbackData modData)
        {
            this.modData = modData;
        }
    }
}