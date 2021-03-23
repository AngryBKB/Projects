using System;
using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class UnitBase : Object
    {
        public int uid;
        public UnitViewer viewer;
        public UnitConfig config;
        
        public readonly Property property = new Property();
        
        public readonly List<AbilityBase> abilities = new List<AbilityBase>();
        public readonly List<ModifierBase> modifiers = new List<ModifierBase>();

        protected override void OnInit(params object[] args)
        {
            config = (UnitConfig) args[0];
            property.Init();
            
            var attackPower = new Numeric();
            attackPower.SetValue(Constants.Numeric_Basic, 100);
            property.AddNumeric(Constants.Property_AttackPower, attackPower);

            foreach (var ability in config.abilities)
            {
                var temp = AbilityCreator.Create(ability);
                AttachAbility(temp);
            }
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

        public void AddModifier<T>(UnitBase caster, AbilityBase ability) where T : ModifierBase, new()
        {
            var type = typeof(T);
            
            var modifier = Create<T>(ability);
            modifiers.Add(modifier);
        }

        public void AddModifier(Type type, UnitBase caster, AbilityBase ability)
        {
            var modifier = Create(type, ability);
        }

        public void AddModifier(ModifierBase modifier)
        {
            modifiers.Add(modifier);
            if (modifier.modifiedProperties == null)
            {
                return;
            }
            
            foreach (var modified in modifier.modifiedProperties)
            {
                property.AddValue(modified.Key, modified.Value);
            }
        }

        public void RemoveModifier(ModifierBase modifier)
        {
            modifiers.Remove(modifier);
            if (modifier.modifiedProperties == null)
            {
                return;
            }
            
            foreach (var modified in modifier.modifiedProperties)
            {
                property.RemoveValue(modified.Key, modified.Value);
            }
        }

        public AbilityBase GetAbilityById(int abilityId)
        {
            foreach (var ability in abilities)
            {
                if (ability.config.ID == abilityId)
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

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (viewer != null)
            {
                UnityEngine.Object.Destroy(viewer.gameObject);
                viewer = null;
            }
        }
    }
}