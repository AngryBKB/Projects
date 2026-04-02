using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class RPGUI : MonoBehaviour
    {
        public HeadUI headUI;
        public EffectUIContainer effectUIContainer;
        public AbilityUIContainer abilityUIContainer;
        public HealthManaUIBar healthManaUIBar;
        public AttributesUI attributesUI;
        public ShieldsUI shieldsUI;
        
        private RPGUnit unit;

        private void Start()
        {
            attributesUI.Hide();
            headUI.showDetailUIEvent += OnShowDetailUI;
            headUI.hideDetailUIEvent += OnHideDetailUI;
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            headUI.OnUpdate(deltaTime);
            effectUIContainer.OnUpdate(deltaTime);
            abilityUIContainer.OnUpdate(deltaTime);
            healthManaUIBar.OnUpdate(deltaTime);
        }

        public void SetUnit(RPGUnit newUnit)
        {
            if (unit == newUnit)
            {
                return;
            }

            unit = newUnit;
            UpdateAllUI();
        }

        private void UpdateAllUI()
        {
            headUI.OnUnitChange(unit);
            abilityUIContainer.OnUnitChange(unit);
            healthManaUIBar.OnUnitChange(unit);
            effectUIContainer.OnUnitChange(unit);
            attributesUI.OnUnitChange(unit);
            shieldsUI.OnUnitChange(unit);
        }

        private void OnShowDetailUI()
        {
            attributesUI.Show(unit);
        }

        private void OnHideDetailUI()
        {
            attributesUI.Hide();
        }
        
        public RPGUnit GetUnit()
        {
            return unit;
        }

        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return unit.GetAbilitySystemComponent();
        }

        private void OnDestroy()
        {
            headUI.showDetailUIEvent -= OnShowDetailUI;
            headUI.hideDetailUIEvent -= OnHideDetailUI;
        }
    }
}