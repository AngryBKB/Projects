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
        
        private static readonly GameplayAttributeDefinition MaxPhysicalShield;
        
        [HideGameplayAttribute]
        private static readonly GameplayAttributeDefinition PhysicalShield;
        
        private static readonly GameplayAttributeDefinition MaxMagicalShield;
        
        [HideGameplayAttribute]
        private static readonly GameplayAttributeDefinition MagicalShield;

        private static readonly GameplayAttributeDefinition Damage;
        private static readonly GameplayAttributeDefinition Healing;

        private static readonly string fullName = typeof(RPGAttributeSet).FullName;
        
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
            else if (attribute == GetMaxPhysicalShieldAttribute())
            {
                if (newValue > oldValue)
                {
                    var delta = newValue - oldValue;
                    SetPhysicalShield(GetPhysicalShield() + delta);
                }
                else if (newValue < oldValue)
                {
                    if (GetPhysicalShield() > newValue)
                    {
                        SetPhysicalShield(newValue);
                    }
                }
            }
            else if (attribute == GetMaxMagicalShieldAttribute())
            {
                if (newValue > oldValue)
                {
                    var delta = newValue - oldValue;
                    SetMagicalShield(GetMagicalShield() + delta);
                }
                else if (newValue < oldValue)
                {
                    if (GetMagicalShield() > newValue)
                    {
                        SetMagicalShield(newValue);
                    }
                }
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
            else if (attribute == GetPhysicalShieldAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxPhysicalShield());
            }
            else if (attribute == GetMaxPhysicalShieldAttribute())
            {
                newValue = Mathf.Max(newValue, 0);
            }
            else if (attribute == GetMagicalShieldAttribute())
            {
                newValue = Mathf.Clamp(newValue, 0, GetMaxMagicalShield());
            }
            else if (attribute == GetMaxMagicalShieldAttribute())
            {
                newValue = Mathf.Max(newValue, 0);
            }
        }

        public override void PostGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            //base.PostGameplayEffectExecute(data);
            var attribute = data.evaluatedData.attribute;
            if (attribute == GetDamageAttribute())
            {
                HandleDamage(data);
            }
            else if (attribute == GetHealingAttribute())
            {
                var healing = GetHealing();
                SetHealing(0);
                
                SetHealth(GetHealth() + healing);
            }
        }

        private void HandleDamage(in GameplayEffectModCallbackData data)
        {
            var originalDamage = GetDamage();
            if (originalDamage <= 0)
            {
                return;
            }

            SetDamage(0);

            GetAttributeMinValue(GetHealthAttribute(), out var minHealth);
            if (GetHealth() < minHealth)
            {
                Log.Debug($"Health is already less than {minHealth}!", owner);
                return;
            }

            var context = data.spec.GetContext();
            var effectCauser = context.GetEffectCauser();

            var instigatorAbilitySystemComponent = context.GetInstigatorAbilitySystemComponent();
            bool hasInstigatorAbilitySystemComponent;
            if (instigatorAbilitySystemComponent != null)
            {
                var damageIncrease = instigatorAbilitySystemComponent.GetAttributeValue(GetDamageIncreaseAttribute());
                originalDamage *= damageIncrease;

                hasInstigatorAbilitySystemComponent = true;
            }
            else
            {
                hasInstigatorAbilitySystemComponent = false;
            }

            var damageTag = RPGGameUtils.FindDamageTag(data.spec);

            float damageDone;
            var shieldDone = 0f;

            if (damageTag == RPGGameplayTags.Damage_Physical)
            {
                var armor = GetArmor();
                var defense = 0.06f * armor / (1 + 0.06f * Mathf.Abs(armor));
                damageDone = originalDamage * (1 - defense);

                var shieldValue = GetPhysicalShield();
                if (shieldValue > 0)
                {
                    shieldDone = Mathf.Min(shieldValue, damageDone);
                    damageDone -= shieldDone;
                }

                Log.DebugFormat("Physical Damage: originalDamage:{0}, armor:{1}, defense:{2}, damageDone:{3}, shieldDone:{4}", originalDamage, armor, defense, damageDone, shieldDone);
            }
            else if (damageTag == RPGGameplayTags.Damage_Magical)
            {
                var magicResistance = GetMagicResistance();
                damageDone = originalDamage * (1 - magicResistance);

                var shieldValue = GetMagicalShield();
                if (shieldValue > 0)
                {
                    shieldDone = Mathf.Min(shieldValue, damageDone);
                    damageDone -= shieldDone;
                }

                Log.DebugFormat("Magical Damage: originalDamage:{0}, magicResistance:{1}, damageDone:{2}, shieldDone:{3}", originalDamage, magicResistance, damageDone, shieldDone);
            }
            else if (damageTag == RPGGameplayTags.Damage_Pure)
            {
                damageDone = originalDamage;
                Log.DebugFormat("Pure Damage: originalDamage:{0}, damageDone:{1}", originalDamage, damageDone);
            }
            else
            {
                Log.WarningFormat("Unknown Damage Tag: {0}", damageTag);
                return;
            }

            if (damageDone > 0 || shieldDone > 0)
            {
                var owingActor = GetOwningActor();

                using var damageData = GameplayCustomDataPool.Get<RPGDamageData>();
                damageData.Setup(damageTag, originalDamage, damageDone, shieldDone);

                using var damageDataTarget = GameplayCustomDataPool.Get<RPGDamageData>();
                damageDataTarget.Setup(damageTag, originalDamage, damageDone, shieldDone, RPGDamageTo.Target);
                
                {
                    var eventTag = RPGGameplayTags.Event_Damage;

                    var payload = new GameplayEventData(eventTag, effectCauser, owingActor, 0, damageData);
                    owner.HandleGameplayEvent(payload);

                    if (hasInstigatorAbilitySystemComponent)
                    {
                        payload = new GameplayEventData(eventTag, effectCauser, owingActor, 0, damageDataTarget);
                        instigatorAbilitySystemComponent.HandleGameplayEvent(payload);
                    }

                    var message = new RPGMessage(effectCauser, owingActor, damageData);
                    RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, message);
                }

                if (shieldDone > 0)
                {
                    if (damageTag == RPGGameplayTags.Damage_Physical)
                    {
                        SetPhysicalShield(GetPhysicalShield() - shieldDone);
                    }
                    else if (damageTag == RPGGameplayTags.Damage_Magical)
                    {
                        SetMagicalShield(GetMagicalShield() - shieldDone);
                    }
                }

                var health = GetHealth();
                if (damageDone > 0)
                {
                    health -= damageDone;
                    SetHealth(health);
                }

                var isHealthOut = health < minHealth;

                {
                    var eventTag = RPGGameplayTags.Event_Damage_Taken;

                    var payload = new GameplayEventData(eventTag, effectCauser, owingActor, 0, damageData);
                    owner.HandleGameplayEvent(payload);

                    if (hasInstigatorAbilitySystemComponent)
                    {
                        payload = new GameplayEventData(eventTag, effectCauser, owingActor, 0, damageDataTarget);
                        instigatorAbilitySystemComponent.HandleGameplayEvent(payload);
                    }

                    var message = new RPGMessage(effectCauser, owingActor, damageData);
                    RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, message);
                }

                if (isHealthOut && GetHealth() < minHealth)
                {
                    var eventTag = RPGGameplayTags.Event_Health_Out;

                    using var healthOutData = GameplayCustomDataPool.Get<RPGHealthOutData>();
                    healthOutData.modData = data;
                    
                    var payload = new GameplayEventData(eventTag, effectCauser, owingActor, 0, healthOutData);
                    owner.HandleGameplayEvent(payload);

                    var message = new RPGMessage(effectCauser, owingActor, healthOutData);
                    RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, message);
                }
            }
        }

        public static bool GetAttributeMinValue(in GameplayAttribute gameplayAttribute, out float value)
        {
            if (gameplayAttribute == GetHealthAttribute())
            {
                value = 1;
                return true;
            }

            if (gameplayAttribute == GetManaAttribute())
            {
                value = 0;
                return true;
            }

            Log.WarningFormat("Unknown Attribute: {0}", gameplayAttribute);
            
            value = 0;
            return false;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMaxHealthAttribute()
        {
            return GetAttribute(fullName, nameof(MaxHealth));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetHealthAttribute()
        {
            return GetAttribute(fullName, nameof(Health));
        }
                
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetHealthRegenAttribute()
        {
            return GetAttribute(fullName, nameof(HealthRegen));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMaxManaAttribute()
        {
            return GetAttribute(fullName, nameof(MaxMana));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetManaAttribute()
        {
            return GetAttribute(fullName, nameof(Mana));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetManaRegenAttribute()
        {
            return GetAttribute(fullName, nameof(ManaRegen));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetAttackDamageAttribute()
        {
            return GetAttribute(fullName, nameof(AttackDamage));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetArmorAttribute()
        {
            return GetAttribute(fullName, nameof(Armor));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMagicResistanceAttribute()
        {
            return GetAttribute(fullName, nameof(MagicResistance));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetDamageIncreaseAttribute()
        {
            return GetAttribute(fullName, nameof(DamageIncrease));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMovementSpeedAttribute()
        {
            return GetAttribute(fullName, nameof(MovementSpeed));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetTurnRateAttribute()
        {
            return GetAttribute(fullName, nameof(TurnRate));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetExpAttribute()
        {
            return GetAttribute(fullName, nameof(Exp));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMaxPhysicalShieldAttribute()
        {
            return GetAttribute(fullName, nameof(MaxPhysicalShield));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetPhysicalShieldAttribute()
        {
            return GetAttribute(fullName, nameof(PhysicalShield));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMaxMagicalShieldAttribute()
        {
            return GetAttribute(fullName, nameof(MaxMagicalShield));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetMagicalShieldAttribute()
        {
            return GetAttribute(fullName, nameof(MagicalShield));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetDamageAttribute()
        {
            return GetAttribute(fullName, nameof(Damage));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAttribute GetHealingAttribute()
        {
            return GetAttribute(fullName, nameof(Healing));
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
        public float GetMaxPhysicalShield()
        {
            return GetAttributeValue(GetMaxPhysicalShieldAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetMaxPhysicalShield(float value)
        {
            SetAttributeValue(GetMaxPhysicalShieldAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetPhysicalShield()
        {
            return GetAttributeValue(GetPhysicalShieldAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetPhysicalShield(float value)
        {
            SetAttributeValue(GetPhysicalShieldAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetMaxMagicalShield()
        {
            return GetAttributeValue(GetMaxMagicalShieldAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetMaxMagicalShield(float value)
        {
            SetAttributeValue(GetMaxMagicalShieldAttribute(), value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetMagicalShield()
        {
            return GetAttributeValue(GetMagicalShieldAttribute());
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetMagicalShield(float value)
        {
            SetAttributeValue(GetMagicalShieldAttribute(), value);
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