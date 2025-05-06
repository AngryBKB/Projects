using System.Runtime.CompilerServices;
using Framework.GameplayAbilities;
using Framework.Logger;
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

        private static readonly GameplayAttributeDefinition AttackDamage;
        private static readonly GameplayAttributeDefinition Armor;
        private static readonly GameplayAttributeDefinition MagicResistance;

        private static readonly GameplayAttributeDefinition DamageIncrease;

        private static readonly GameplayAttributeDefinition MovementSpeed;
        private static readonly GameplayAttributeDefinition TurnRate;
        private static readonly GameplayAttributeDefinition Exp;

        private static readonly GameplayAttributeDefinition Damage;
        private static readonly GameplayAttributeDefinition Healing;
        
        public override void PreAttributeChange(in GameplayAttribute attribute, ref float newValue)
        {
            //base.PreAttributeChange(in attribute, ref newValue);
            ClampAttribute(attribute, ref newValue);
        }

        public override void PostAttributeChange(in GameplayAttribute attribute, float oldValue, float newValue)
        {
            //base.PostAttributeChange(in attribute, oldValue, newValue);
            if (attribute == GetMaxHealthAttribute())
            {
                AdjustAttributeForMaxChange(GetHealthAttribute(), oldValue, newValue);
            }
            else if (attribute == GetMaxManaAttribute())
            {
                AdjustAttributeForMaxChange(GetManaAttribute(), oldValue, newValue);
            }
        }

        public override void PreAttributeBaseChange(in GameplayAttribute attribute, ref float newValue)
        {
            //base.PreAttributeBaseChange(in attribute, ref newValue);
            ClampAttribute(attribute, ref newValue);
        }

        private void AdjustAttributeForMaxChange(in GameplayAttribute affectedAttribute, float oldMaxValue, float newMaxValue)
        {
            if (!AbilitySystemHelper.IsNearlyEqual(newMaxValue, oldMaxValue) && owner != null)
            {
                var currentValue = GetAttributeValue(in affectedAttribute);
                currentValue = oldMaxValue > 0 ? currentValue * newMaxValue / oldMaxValue : newMaxValue;
                owner.SetAttributeBaseValue(in affectedAttribute, currentValue);
            }
        }

        private void ClampAttribute(in GameplayAttribute attribute, ref float newValue)
        {
            if (attribute == GetHealthAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxHealth());
            }
            else if (attribute == GetMaxHealthAttribute())
            {
                newValue = Mathf.Max(newValue, 1);
            }
            else if (attribute == GetManaAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxMana());
            }
            else if (attribute == GetMaxManaAttribute())
            {
                newValue = Mathf.Max(newValue, 1);
            }
        }

        public override void PostGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            //base.PostGameplayEffectExecute(data);
            var attribute = data.evaluatedData.attribute;
            if (attribute == GetDamageAttribute())
            {
                var context = data.spec.GetContext();
                var effectCauser = context.GetEffectCauser();
                var owingActor = GetOwningActor();
                
                var originalDamage = GetDamage();
                SetDamage(0);
                
                var instigatorAbilitySystemComponent = context.GetInstigatorAbilitySystemComponent();
                var damageIncrease = instigatorAbilitySystemComponent.GetAttributeValue(GetDamageIncreaseAttribute());
                originalDamage *= damageIncrease;
                
                if (originalDamage > 0)
                {
                    {
                        var eventTag = RPGGameplayTags.Event_Damage;
                        var damageData = new RPGDamageData(originalDamage);

                        var payload = new GameplayEventData(eventTag, effectCauser, owingActor, 0, damageData);
                        owner.HandleGameplayEvent(payload);

                        context.GetInstigatorAbilitySystemComponent().HandleGameplayEvent(payload);

                        var message = new RPGMessage(effectCauser, owingActor, damageData);
                        RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, message);
                    }

                    var damageDone = 0f;
                    var damageTag = RPGGameUtils.FindDamageTag(data.spec);
                    if (damageTag == RPGGameplayTags.Damage_Physical)
                    {
                        var armor = GetArmor();
                        var defense = 0.06f * armor / (1 + 0.06f * Mathf.Abs(armor));
                        damageDone = originalDamage * (1 - defense);
                        
                        Log.WarningFormat("Physical Damage: originalDamage:{0}, armor:{1}, defense:{2}, damageDone:{3}", originalDamage, armor, defense, damageDone);
                    }
                    else if (damageTag == RPGGameplayTags.Damage_Magical)
                    {
                        var magicResistance = GetMagicResistance();
                        
                        damageDone = originalDamage * (1 - magicResistance);
                        
                        Log.WarningFormat("Magical Damage: originalDamage:{0}, magicResistance:{1}, damageDone:{2}", originalDamage, magicResistance, damageDone);
                    }
                    else if (damageTag == RPGGameplayTags.Damage_Pure)
                    {
                        damageDone = originalDamage;
                        Log.WarningFormat("Pure Damage: originalDamage:{0}, damageDone:{1}", originalDamage, damageDone);
                    }
                    else
                    {
                        Log.WarningFormat("Unknown Damage Tag: {0}", damageTag);
                    }

                    if (damageDone > 0)
                    {
                        SetHealth(GetHealth() - damageDone);
                        
                        var eventTag = RPGGameplayTags.Event_Damage_Taken;
                        var damageData = new RPGDamageData(originalDamage, damageDone);
                        
                        var payload = new GameplayEventData(eventTag, effectCauser, owingActor, 0, damageData);
                        owner.HandleGameplayEvent(payload);

                        context.GetInstigatorAbilitySystemComponent().HandleGameplayEvent(payload);
                    
                        var message = new RPGMessage(effectCauser, owingActor, damageData);
                        RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, message);
                    }
                }
            }
            else if (attribute == GetHealingAttribute())
            {
                var healing = GetHealing();
                SetHealing(0);
                
                SetHealth(GetHealth() + healing);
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
        public static GameplayAttribute GetAttackDamageAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(AttackDamage));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetArmorAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Armor));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMagicResistanceAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(MagicResistance));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetDamageIncreaseAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(DamageIncrease));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMovementSpeedAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(MovementSpeed));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetTurnRateAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(TurnRate));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetExpAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Exp));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetDamageAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Damage));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetHealingAttribute()
        {
            return GetAttribute(typeof(RPGAttributeSet), nameof(Healing));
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
        public float GetAttackDamage()
        {
            return GetAttributeValue(GetAttackDamageAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetAttackDamage(float value)
        {
            SetAttributeValue(GetAttackDamageAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetArmor()
        {
            return GetAttributeValue(GetArmorAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetArmor(float value)
        {
            SetAttributeValue(GetArmorAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetMagicResistance()
        {
            return GetAttributeValue(GetMagicResistanceAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetMagicResistance(float value)
        {
            SetAttributeValue(GetMagicResistanceAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetDamageIncrease()
        {
            return GetAttributeValue(GetDamageIncreaseAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetDamageIncrease(float value)
        {
            SetAttributeValue(GetDamageIncreaseAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetMovementSpeed()
        {
            return GetAttributeValue(GetMovementSpeedAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetMovementSpeed(float value)
        {
            SetAttributeValue(GetMovementSpeedAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetTurnRate()
        {
            return GetAttributeValue(GetTurnRateAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetTurnRate(float value)
        {
            SetAttributeValue(GetTurnRateAttribute(), value);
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
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetDamage()
        {
            return GetAttributeValue(GetDamageAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetDamage(float value)
        {
            SetAttributeValue(GetDamageAttribute(), value);
        } 
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetHealing()
        {
            return GetAttributeValue(GetHealingAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetHealing(float value)
        {
            SetAttributeValue(GetHealingAttribute(), value);
        }
    }
}