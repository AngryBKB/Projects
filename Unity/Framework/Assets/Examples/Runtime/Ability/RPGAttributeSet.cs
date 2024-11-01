using System.Runtime.CompilerServices;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class RPGAttributeSet : AttributeSet
    {
        private static readonly GameplayAttributeDefinition MaxHealth;
        private static readonly GameplayAttributeDefinition Health;
        private static readonly GameplayAttributeDefinition HealthRegen;

        private static readonly GameplayAttributeDefinition MaxMana;
        private static readonly GameplayAttributeDefinition Mana;
        private static readonly GameplayAttributeDefinition ManaRegen;

        private static readonly GameplayAttributeDefinition AttackPower;
        private static readonly GameplayAttributeDefinition DefensePower;

        private static readonly GameplayAttributeDefinition Speed;
        private static readonly GameplayAttributeDefinition Exp;
        
        static RPGAttributeSet()
        {
            AddGameplayAttributeMap(typeof(RPGAttributeSet));
        }

        public RPGAttributeSet()
        {
            AddGameplayAttributeData(typeof(RPGAttributeSet));
        }

        public override void PreAttributeChange(in GameplayAttribute attribute, ref float newValue)
        {
            base.PreAttributeChange(in attribute, ref newValue);
            if (attribute == GetHealthAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxHealth());
            }
            else if (attribute == GetManaAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxMana());
            }
        }

        public override void PostAttributeChange(in GameplayAttribute attribute, float oldValue, float newValue)
        {
            base.PostAttributeChange(in attribute, oldValue, newValue);
            if (attribute == GetMaxHealthAttribute())
            {
                AdjustAttributeForMaxChange(GetHealthAttribute(), oldValue, newValue);
            }
            else if (attribute == GetHealthAttribute())
            {
                //newValue = Mathf.Clamp(newValue, 0, GetMaxHealth());
            }
            else if (attribute == GetMaxManaAttribute())
            {
                AdjustAttributeForMaxChange(GetManaAttribute(), oldValue, newValue);
            }
            else if (attribute == GetManaAttribute())
            {
                //newValue = Mathf.Clamp(newValue, 0, GetMaxMana());
            }
        }

        public override void PreAttributeBaseChange(in GameplayAttribute attribute, ref float newValue)
        {
            base.PreAttributeBaseChange(in attribute, ref newValue);
            if (attribute == GetHealthAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxHealth());
            }
            else if (attribute == GetManaAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxMana());
            }
        }

        // public override void PostGameplayEffectExecute(in GameplayEffectModCallbackData data)
        // {
        //     base.PostGameplayEffectExecute(in data);
        //
        //     if (data.evaluatedData.attribute == GetHealthAttribute())
        //     {
        //         SetHealth(Mathf.Clamp(GetHealth(), 0, GetMaxHealth()));
        //     }
        // }

        private void AdjustAttributeForMaxChange(in GameplayAttribute affectedAttribute, float oldMaxValue, float newMaxValue)
        {
            if (!AbilitySystemHelper.IsNearlyEqual(newMaxValue, oldMaxValue) && owner != null)
            {
                var currentValue = GetAttributeValue(in affectedAttribute);
                currentValue = oldMaxValue > 0 ? currentValue * newMaxValue / oldMaxValue : newMaxValue;
                owner.SetAttributeBaseValue(in affectedAttribute, currentValue);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMaxHealthAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(MaxHealth));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetHealthAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Health));
        }
                
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetHealthRegenAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(HealthRegen));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMaxManaAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(MaxMana));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetManaAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Mana));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetManaRegenAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(ManaRegen));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetAttackPowerAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(AttackPower));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetDefensePowerAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(DefensePower));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetSpeedAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Speed));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetExpAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Exp));
        }

        [MethodImpl((MethodImplOptions)256)]
        public float GetMaxHealth()
        {
            return GetAttributeValue(GetMaxHealthAttribute());
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetMaxHealth(float value)
        {
            SetAttributeValue(GetMaxHealthAttribute(), value);
        }

        [MethodImpl((MethodImplOptions)256)]
        public float GetHealth()
        {
            return GetAttributeValue(GetHealthAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetHealth(float value)
        {
            SetAttributeValue(GetHealthAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetHealthRegen()
        {
            return GetAttributeValue(GetHealthRegenAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetHealthRegen(float value)
        {
            SetAttributeValue(GetHealthRegenAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetMaxMana()
        {
            return GetAttributeValue(GetMaxManaAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetMaxMana(float value)
        {
            SetAttributeValue(GetMaxManaAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetMana()
        {
            return GetAttributeValue(GetManaAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetMana(float value)
        {
            SetAttributeValue(GetManaAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetManaRegen()
        {
            return GetAttributeValue(GetManaRegenAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetManaRegen(float value)
        {
            SetAttributeValue(GetManaRegenAttribute(), value);
        }

        [MethodImpl((MethodImplOptions)256)]
        public float GetAttackPower()
        {
            return GetAttributeValue(GetAttackPowerAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetAttackPower(float value)
        {
            SetAttributeValue(GetAttackPowerAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetDefensePower()
        {
            return GetAttributeValue(GetDefensePowerAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetDefensePower(float value)
        {
            SetAttributeValue(GetDefensePowerAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetSpeed()
        {
            return GetAttributeValue(GetSpeedAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetSpeed(float value)
        {
            SetAttributeValue(GetSpeedAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetExp()
        {
            return GetAttributeValue(GetExpAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetExp(float value)
        {
            SetAttributeValue(GetExpAttribute(), value);
        }
    }
}