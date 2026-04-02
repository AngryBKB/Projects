using Framework.GameplayAbilities;
using Framework.GameplayTags;

namespace Examples
{
    public class RPGDamageData : GameplayCustomData
    {
        public GameplayTag damageTag;
        public float originalDamage;
        public float damageDone;
        public float shieldDone;
        public RPGDamageTo damageTo;
        
        public void Setup(GameplayTag inDamageTag = default, float inOriginalDamage = 0, float inDamageDone = 0, float inShieldDone = 0, RPGDamageTo inDamageTo = RPGDamageTo.Self)
        {
            damageTag = inDamageTag;
            originalDamage = inOriginalDamage;
            damageDone = inDamageDone;
            shieldDone = inShieldDone;
            damageTo = inDamageTo;
        }

        public override void Clear()
        {
            damageTag = GameplayTag.Empty;
            originalDamage = 0;
            damageDone = 0;
            shieldDone = 0;
            damageTo = RPGDamageTo.Self;
        }
        
        public override string ToString()
        {
            return string.Format("damageTag:{0}, originalDamage:{1}, damageDone:{2}, shieldDone:{3}, damageTo:{4}", damageTag, originalDamage, damageDone, shieldDone, damageTo);
        }
    }

    public enum RPGDamageTo
    {
        Self,
        Target,
    }
    
    public class RPGHealthOutData : GameplayCustomData
    {
        public GameplayEffectModCallbackData modData;

        public override void Clear()
        {
            modData = new GameplayEffectModCallbackData();
        }
    }

    [System.Flags]
    public enum RPGUnitTeam
    {
        None = 0,
        Friendly = 1 << 0,
        Neutral = 1 << 1,
        Enemy = 1 << 2,
    }
    
    [System.Flags]
    public enum RPGUnitType
    {
        None = 0,
        Hero = 1 << 0, //英雄
        Creep = 1 << 1, //野怪
        Building = 1 << 2, //建筑
        All = Hero | Creep | Building,
    }
}