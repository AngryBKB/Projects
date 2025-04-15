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
        
        [SerializeField]
        private RPGCharacter character;
        
        private AbilitySystemComponent abilitySystemComponent;

        private readonly List<KeyCode> activateKeyCodes = new List<KeyCode>(4)
        {
            KeyCode.Alpha1,
            KeyCode.Alpha2,
            KeyCode.Alpha3,
            KeyCode.Alpha4
        };

        private void Start()
        {
            if (character == null)
            {
                var newCharacter = FindObjectOfType<RPGCharacter>();
                SetCharacter(newCharacter);
            }
            else
            {
                OnCharacterChange();
            }
        }

        private void Update()
        {
            var count = activateKeyCodes.Count;
            for (var i = 0; i < count; i++)
            {
                if (Input.GetKeyDown(activateKeyCodes[i]))
                {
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
            
            if (Input.GetKeyDown(KeyCode.Q))
            {
                SwitchCharacter(-1);
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                SwitchCharacter(1);
            }
            
            Move();
        }

        private void Move()
        {
            var input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            input = Vector3.ClampMagnitude(input, 1);
            character.Move(input);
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

            SetCharacterInternal(newCharacter);
        }

        private void SetCharacterInternal(RPGCharacter newCharacter)
        {
            character = newCharacter;
            OnCharacterChange();
        }

        private void OnCharacterChange()
        {
            abilitySystemComponent = character.GetAbilitySystemComponent();
            rpgUI.SetCharacter(character);
        }
    }
}