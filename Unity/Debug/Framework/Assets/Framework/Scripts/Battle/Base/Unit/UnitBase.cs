using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class UnitBase
    {
        public int id;
        public string name;
        
        public readonly Property property = new Property();
        
        public readonly List<AbilityBase> abilities = new List<AbilityBase>();
        public readonly List<ModifierBase> modifiers = new List<ModifierBase>();

        public virtual void OnCreate()
        {
            property.Init();
        }

        public void AttachAbility(AbilityBase ability)
        {
            abilities.Add(ability);
            ability.OnAttach(this);
        }

        public void DetachAbility(AbilityBase ability)
        {
            ability.OnDetach();
            abilities.Remove(ability);
        }

        public void AddModifier(ModifierBase modifier)
        {
            modifiers.Add(modifier);
            if (modifier.properties == null)
            {
                return;
            }
            
            foreach (var modifierProperty in modifier.properties)
            {
                property.AddValue(modifierProperty.Key, modifierProperty.Value);
            }
        }

        public void RemoveModifier(ModifierBase modifier)
        {
            modifiers.Remove(modifier);
            if (modifier.properties == null)
            {
                return;
            }
            
            foreach (var modifierProperty in modifier.properties)
            {
                property.RemoveValue(modifierProperty.Key, modifierProperty.Value);
            }
        }

        public AbilityBase GetAbilityById(int abilityId)
        {
            foreach (var ability in abilities)
            {
                if (ability.id == abilityId)
                {
                    return ability;
                }
            }

            return null;
        }

        public ModifierBase GetModifierById(int modifierId)
        {
            foreach (var modifier in modifiers)
            {
                if (modifier.id == modifierId)
                {
                    return modifier;
                }
            }

            return null;
        }
    }
}