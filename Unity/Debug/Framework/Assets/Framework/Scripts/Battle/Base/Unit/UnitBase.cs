using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class UnitBase : Entity
    {
        public int uid;
        public UnitViewer viewer { get; private set; }
        public UnitConfig config { get; private set; }
        
        public readonly Property property = new Property();
        public readonly List<AbilityBase> abilities = new List<AbilityBase>();
        public readonly List<ModifierBase> modifiers = new List<ModifierBase>();

        public void OnInit(UnitConfig config, UnitViewer viewer)
        {
            this.config = config;
            this.viewer = viewer;
            property.Init();
            
            var attackPower = new Numeric();
            attackPower.SetValue(Constants.Numeric_Basic, 100);
            property.AddNumeric(Constants.Property_AttackPower, attackPower);

            foreach (var ability in this.config.abilities)
            {
                var temp = BattleUtil.CreateAbility(ability);
                AttachAbility(temp);
            }
        }

        public void AttachAbility(AbilityBase ability)
        {
            abilities.Add(ability);
            AttachChild(ability);
            ability.OnAttach();
        }

        public void DetachAbility(AbilityBase ability)
        {
            abilities.Remove(ability);
            ability.OnDetach();
            DetachChild(ability);
        }

        public void AddModifier(int modifierId, AbilityBase ability, UnitBase caster, float duration = -1)
        {
            var modifier = GetModifierById(modifierId);
            if (modifier == null)
            {
                modifier = BattleUtil.CreateModifier(modifierId, this, ability, caster, duration);
                AddModifier(modifier);
            }
            else
            {
                foreach (var modified in modifier.modifiedProperties)
                {
                    property.RemoveValue(modified.property, modified.value);
                }

                modifier.Refresh(ability, caster, duration);
                
                foreach (var modified in modifier.modifiedProperties)
                {
                    property.AddValue(modified.property, modified.value);
                }
            }
        }

        private void AddModifier(ModifierBase modifier)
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