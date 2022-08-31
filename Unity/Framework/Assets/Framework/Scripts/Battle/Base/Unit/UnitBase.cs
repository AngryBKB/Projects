using System.Collections.Generic;
using Framework.Core;

namespace Framework.Battle
{
    public abstract class UnitBase : Entity
    {
        public UnitViewer viewer { get; private set; }
        public UnitConfig config { get; private set; }
        
        public uint states { get; private set; }
        public readonly Property property = new Property();
        public readonly GameEvent<uint> events = new GameEvent<uint>();
        protected readonly List<ModifierBase> modifiers = new List<ModifierBase>();
        protected readonly List<AbilityBase> abilities = new List<AbilityBase>();

        private readonly List<int> executeOrders = new List<int>();
        
        public float curHp { get; private set; }
        public float maxHp { get; private set; }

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
                AddAbility(config.abilities[i], i);
            }
        }

        public AbilityBase AddAbility(int id, int index)
        {
            var ability = BattleUtil.CreateAbility(id, this);
            abilities.Add(ability);
            ability.index = index;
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
            ability.Spell();
        }

        public void AddModifier(int modifierId, AbilityBase ability, UnitBase caster, float duration = -1)
        {
            var modifier = GetModifierByIdAndCaster(modifierId, caster);
            if (modifier == null || !modifier.config.isCover)
            {
                modifier = BattleUtil.CreateModifier(modifierId, this, ability, caster, duration);
                modifiers.Add(modifier);
            }
            else
            {
                CalculateModifierBonus(modifier, false, false);
                modifier.Refresh(duration);
            }

            CalculateModifierBonus(modifier);
        }

        public void RemoveModifier(ModifierBase modifier)
        {
            modifiers.Remove(modifier);
            CalculateModifierBonus(modifier, false);
            modifier.OnRemoved();
            Destroy(modifier);
        }

        private void CalculateModifierBonus(ModifierBase modifier, bool add = true, bool calculateState = true)
        {
            var attrs = modifier.GetAttributes();
            var values = modifier.GetAttributeValues();
            for (var i = 0; i < attrs.Length; i++)
            {
                if (add)
                {
                    property.AddValue(attrs[i], values[i]);
                }
                else
                {
                    property.RemoveValue(attrs[i], values[i]);
                }
            }

            if (!calculateState || modifier.GetStates().Length == 0)
            {
                return;
            }

            var oldStates = states;
            states = Constants.State_None;
            foreach (var mod in modifiers)
            {
                foreach (var state in mod.GetStates())
                {
                    states |= state;
                }
            }

            if (oldStates != states)
            {
                events.Dispatch(Constants.Unit_Event_StateChanged, oldStates, states);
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

        #region Events

        // public void AddEvent(uint key, OnEvent onEvent)
        // {
        //     gameEvent.Add(key, onEvent);
        // }
        //
        // public void RemoveEvent(uint key, OnEvent onEvent)
        // {
        //     gameEvent.Remove(key, onEvent);
        // }
        //
        // public void DispatchEvent(uint key, params object[] args)
        // {
        //     gameEvent.Dispatch(key, args);
        // }

        #endregion

        protected override void OnDestroy()
        {
            if (viewer != null)
            {
                viewer.Destroy();
                viewer = null;
            }
            
            events.Dispose();
        }
    }
}