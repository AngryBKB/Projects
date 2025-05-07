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
        
        private RPGCharacter character;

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

        public void SetCharacter(RPGCharacter newCharacter)
        {
            if (character == newCharacter)
            {
                return;
            }

            character = newCharacter;
            UpdateAllUI();
        }

        private void UpdateAllUI()
        {
            headUI.OnCharacterChange(character);
            abilityUIContainer.OnCharacterChange(character);
            healthManaUIBar.OnCharacterChange(character);
            effectUIContainer.OnCharacterChange(character);
            attributesUI.OnCharacterChange(character);
            shieldsUI.OnCharacterChange(character);
        }

        private void OnShowDetailUI()
        {
            attributesUI.Show(character);
        }

        private void OnHideDetailUI()
        {
            attributesUI.Hide();
        }
        
        public RPGCharacter GetCharacter()
        {
            return character;
        }

        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return character.GetAbilitySystemComponent();
        }

        private void OnDestroy()
        {
            headUI.showDetailUIEvent -= OnShowDetailUI;
            headUI.hideDetailUIEvent -= OnHideDetailUI;
        }
    }
}