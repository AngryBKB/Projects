using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class RPGUI : MonoBehaviour
    {
        public HeadUI headUI;
        public EffectUIContainer effectUIContainer;
        public AbilityUIContainer abilityUIContainer;
        public AttributeUIBar hpUIBar;
        public AttributeUIBar manaUIBar;

        public AttributesUI attributesUI;
        
        private RPGCharacter character;

        private void Start()
        {
            headUI.showDetailUIEvent += OnShowDetailUI;
            headUI.hideDetailUIEvent += OnHideDetailUI;
            character = GameObject.Find("Hero").GetComponent<RPGCharacter>();
            UpdateAllUI();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                var characters = FindObjectsByType<RPGCharacter>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (var c in characters)
                {
                    if (c != character)
                    {
                        OnCharacterChange(c);
                        break;
                    }
                }
            }

            var deltaTime = Time.deltaTime;
            headUI.OnUpdate(deltaTime);
            effectUIContainer.OnUpdate(deltaTime);
            abilityUIContainer.OnUpdate(deltaTime);
            hpUIBar.OnUpdate(deltaTime);
            manaUIBar.OnUpdate(deltaTime);
        }

        private void OnCharacterChange(RPGCharacter newCharacter)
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
            hpUIBar.OnCharacterChange(character);
            manaUIBar.OnCharacterChange(character);
            effectUIContainer.OnCharacterChange(character);
            attributesUI.OnCharacterChange(character);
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