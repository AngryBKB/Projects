using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class UnitBase : Object
    {
        public int uid;
        public UnitViewer viewer;
        public UnitConfig config { get; private set; }
        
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
                var temp = BattleUtil.CreateAbility(ability);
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

        public void AddModifier(int modifierId, AbilityBase ability, UnitBase caster, float duration = -1)
        {
            var modifier = GetModifierById(modifierId);
            if (modifier == null)
            {
                modifier = BattleUtil.CreateModifier(modifierId, ability, caster, this, duration);
                AddModifier(modifier);
            }
            else
            {
                foreach (var modified in modifier.modifiedProperties)
                {
                    property.RemoveValue(modified.property, modified.value);
                }

                modifier.Refresh(ability, caster, this, duration);
                
                foreach (var modified in modifier.modifiedProperties)
                {
                    property.AddValue(modified.property, modified.value);
                }
            }
        }

        public void AddModifier(ModifierBase modifier)
        {
            modifiers.Add(modifier);
            foreach (var modified in modifier.modifiedProperties)
            {
                property.AddValue(modified.property, modified.value);
            }
        }

        public void RemoveModifier(ModifierBase modifier)
        {
            modifiers.Remove(modifier);
            foreach (var modified in modifier.modifiedProperties)
            {
                property.RemoveValue(modified.property, modified.value);
            }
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