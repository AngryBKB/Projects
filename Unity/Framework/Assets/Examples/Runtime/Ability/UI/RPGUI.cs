using System;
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
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                SwitchCharacter(-1);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                SwitchCharacter(1);
            }
            
            var deltaTime = Time.deltaTime;
            headUI.OnUpdate(deltaTime);
            effectUIContainer.OnUpdate(deltaTime);
            abilityUIContainer.OnUpdate(deltaTime);
            healthManaUIBar.OnUpdate(deltaTime);
        }

        private void SwitchCharacter(int dir)
        {
            var characters = FindObjectsByType<RPGCharacter>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            var index = Array.IndexOf(characters, character);
            if (index < 0)
            {
                index = 0;
            }
            else
            {
                var end = characters.Length - 1;
                
                index += dir;
                if (index < 0)
                {
                    index = end;
                }
                else if (index > end)
                {
                    index = 0;
                }
            }

            OnCharacterChange(characters[index]);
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
            healthManaUIBar.OnCharacterChange(character);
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