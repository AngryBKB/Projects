using System.Runtime.CompilerServices;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class RPGAttributeSet : AttributeSet
    {
        private static readonly GameplayAttributeDefinition MaxHealth;
        private static readonly GameplayAttributeDefinition Health;

        private static readonly GameplayAttributeDefinition MaxMana;
        private static readonly GameplayAttributeDefinition Mana;

        private static readonly GameplayAttributeDefinition Speed;
        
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

        public override void PostAttributeChange(in GameplayAttribute attribute, float oldValue)
        {
            base.PostAttributeChange(in attribute, oldValue);
            if (attribute == GetMaxHealthAttribute())
            {
                AdjustAttributeForMaxChange(GetHealthAttribute(), in attribute, oldValue);
            }
            else if (attribute == GetHealthAttribute())
            {
                //newValue = Mathf.Clamp(newValue, 0, GetMaxHealth());
            }
            else if (attribute == GetMaxManaAttribute())
            {
                AdjustAttributeForMaxChange(GetManaAttribute(), in attribute, oldValue);
            }
            else if (attribute == GetManaAttribute())
            {
                //newValue = Mathf.Clamp(newValue, 0, GetMaxMana());
            }
        }

        public override void PostGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            base.PostGameplayEffectExecute(in data);

            // if (data.evaluatedData.attribute == GetHealthAttribute())
            // {
            //     SetHealth(Mathf.Clamp(GetHealth(), 0, GetMaxHealth()));
            // }
        }

        private void AdjustAttributeForMaxChange(in GameplayAttribute affectedAttribute, in GameplayAttribute maxAttribute, float oldMaxValue)
        {
            if (owner != null)
            {
                var currentMaxValue = GetAttributeValue(in maxAttribute);
                if (!AbilitySystemHelper.IsNearlyEqual(currentMaxValue, oldMaxValue))
                {
                    var currentValue = GetAttributeValue(in affectedAttribute);
                    currentValue = oldMaxValue > 0 ? currentValue * currentMaxValue / oldMaxValue : currentMaxValue;
                    owner.SetAttributeBaseValue(in affectedAttribute, currentValue);
                }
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
        public static GameplayAttribute GetSpeedAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Speed));
        }
        
        public float GetMaxHealth()
        {
            return GetAttributeValue(GetMaxHealthAttribute());
        }

        public void SetMaxHealth(float value)
        {
            SetAttributeValue(GetMaxHealthAttribute(), value);
        }

        public float GetHealth()
        {
            return GetAttributeValue(GetHealthAttribute());
        }
        
        public void SetHealth(float value)
        {
            SetAttributeValue(GetHealthAttribute(), value);
        }
        
        public float GetMaxMana()
        {
            return GetAttributeValue(GetMaxManaAttribute());
        }
        
        public void SetMaxMana(float value)
        {
            SetAttributeValue(GetMaxManaAttribute(), value);
        }
        
        public float GetMana()
        {
            return GetAttributeValue(GetManaAttribute());
        }
        
        public void SetMana(float value)
        {
            SetAttributeValue(GetManaAttribute(), value);
        }

        public float GetSpeed()
        {
            return GetAttributeValue(GetSpeedAttribute());
        }
        
        public void SetSpeed(float value)
        {
            SetAttributeValue(GetSpeedAttribute(), value);
        }
    }
}