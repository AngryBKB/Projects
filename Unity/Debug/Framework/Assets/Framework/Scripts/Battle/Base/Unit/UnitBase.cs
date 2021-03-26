using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class UnitBase : Entity
    {
        public int uid;
        public UnitViewer viewer { get; private set; }
        public UnitConfig config { get; private set; }
        
        public readonly Property property = new Property();
        protected readonly List<AbilityBase> abilities = new List<AbilityBase>();
        public readonly List<ModifierBase> modifiers = new List<ModifierBase>();

        public void OnInit(UnitConfig config, UnitViewer viewer)
        {
            this.config = config;
            this.viewer = viewer;
            property.Init();
            
            var attackPower = new Numeric();
            attackPower.SetValue(Constants.Numeric_Basic, 100);
            property.AddNumeric(Constants.Property_AttackPower, attackPower);

            for (var i = 0; i < config.abilities.Length; i++)
            {
                var ability = AddAbility(config.abilities[i]);
                ability.index = i;
            }
        }

        public AbilityBase AddAbility(int id)
        {
            var ability = BattleUtil.CreateAbility(id, this);
            abilities.Add(ability);
            ability.OnAdd();
            return ability;
        }

        public void RemoveAbilityById(int id)
        {
            var ability = GetAbilityById(id);
            RemoveAbility(ability);
        }

        public void RemoveAbilityByIndex(int index)
        {
            var ability = GetAbilityByIndex(index);
            RemoveAbility(ability);
        }

        public void RemoveAbility(AbilityBase ability)
        {
            abilities.Remove(ability);
            ability.OnRemove();
            Destroy(ability);
        }

        public void CastAbilityByIndex(int index)
        {
            var ability = GetAbilityByIndex(index);
            if (ability == null)
            {
                Log.Error($"not find ability for index:{index}");
                return;
            }
            
            ability.Spell();
        }

        public void AddModifier(int modifierId, AbilityBase ability, UnitBase caster, float duration = -1)
        {
            var modifier = GetModifierByIdAndCaster(modifierId, caster);
            if (modifier == null)
            {
                modifier = BattleUtil.CreateModifier(modifierId, this, ability, caster, duration);
                modifiers.Add(modifier);
            }
            else
            {
                modifier.Refresh(ability, duration);
            }

            CalculateModifierBonus(modifier);
        }

        public void RemoveModifier(ModifierBase modifier)
        {
            modifiers.Remove(modifier);
            modifier.OnRemoved();
            RemoveChild(modifier);
            CalculateModifierBonus(modifier);
        }

        private void CalculateModifierBonus(ModifierBase modifier)
        {
            var attrs = modifier.GetAttributes();
            foreach (var attr in attrs)
            {
                var value = modifier.GetAttributeValue(attr);
                property.AddValue(attrs[0], value);
            }

            var states = modifier.GetStates();
            foreach (var state in states)
            {
                var value = modifier.GetStateValue(state);
            }
        }

        public void Death()
        {
            for (int i = modifiers.Count - 1; i >= 0; i--)
            {
                var modifier = modifiers[i];
                if (modifier.RemoveOnDeath())
                {
                    RemoveModifier(modifier);
                }
            }
        }

        public AbilityBase GetAbilityById(int id)
        {
            foreach (var ability in abilities)
            {
                if (ability.config.ID == id)
                {
                    return ability;
                }
            }

            return null;
        }

        public AbilityBase GetAbilityByIndex(int index)
        {
            foreach (var ability in abilities)
            {
                if (ability.index == index)
                {
                    return ability;
                }
            }

            return null;
        }

        public ModifierBase GetModifierById(int id)
        {
            foreach (var modifier in modifiers)
            {
                if (modifier.id == id)
                {
                    return modifier;
                }
            }

            return null;
        }

        public ModifierBase GetModifierByIdAndCaster(int id, UnitBase caster)
        {
            foreach (var modifier in modifiers)
            {
                if (modifier.id == id && modifier.caster == caster)
                {
                    return modifier;
                }
            }

            return null;
        }

        protected override void OnDestroy()
        {
            if (viewer != null)
            {
                viewer.Destroy();
                viewer = null;
            }
        }
    }
}