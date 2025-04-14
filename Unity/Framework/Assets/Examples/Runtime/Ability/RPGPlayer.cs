using System;
using System.Collections.Generic;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class RPGPlayer : MonoBehaviour
    {
        [SerializeField]
        private RPGUI rpgUI;
        
        private RPGCharacter character;
        private AbilitySystemComponent abilitySystemComponent;

        private readonly List<KeyCode> activateKeyCodes = new List<KeyCode>(4)
        {
            KeyCode.Q,
            KeyCode.W,
            KeyCode.E,
            KeyCode.R
        };

        private void Awake()
        {
            var newCharacter = GameObject.Find("Hero").GetComponent<RPGCharacter>();
            SetCharacter(newCharacter);
        }

        private void Update()
        {
            var count = activateKeyCodes.Count;
            for (var i = 0; i < count; i++)
            {
                if (Input.GetKeyDown(activateKeyCodes[i]))
                {
                    abilitySystemComponent.TargetCancel();
                    character.TryActivateAbilityByIndex(i);
                    break;
                }
            }
            
            if (Input.GetMouseButtonDown(0))
            {
                abilitySystemComponent.TargetConfirm();
            }
            else if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.S))
            {
                abilitySystemComponent.TargetCancel();
            }
            
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                SwitchCharacter(-1);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                SwitchCharacter(1);
            }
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

            SetCharacter(characters[index]);
        }

        public void SetCharacter(RPGCharacter newCharacter)
        {
            if (character == newCharacter)
            {
                return;
            }

            character = newCharacter;
            abilitySystemComponent = character.GetAbilitySystemComponent();
            
            rpgUI.SetCharacter(newCharacter);
        }
    }
}