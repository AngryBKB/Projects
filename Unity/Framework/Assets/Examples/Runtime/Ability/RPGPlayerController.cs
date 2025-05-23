using System;
using UnityEngine;
using Framework.Gameplay;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using Framework.GameplayAbilities;

namespace Examples
{
    public class RPGPlayerController : PlayerController
    {
        [SerializeField]
        private RPGUI rpgUI;

        private RPGCharacter character;
        private AbilitySystemComponent abilitySystemComponent;

        private readonly List<KeyCode> activateKeyCodes = new List<KeyCode>(4)
        {
            KeyCode.Alpha1,
            KeyCode.Alpha2,
            KeyCode.Alpha3,
            KeyCode.Alpha4
        };

        protected override void Start()
        {
            base.Start();
            
            var newCharacter = FindObjectOfType<RPGCharacter>();
            Possess(newCharacter);
        }

        public override void Possess(Pawn inPawn)
        {
            base.Possess(inPawn);
            character = (RPGCharacter)inPawn;
            OnCharacterChange();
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
                if (!EventSystem.current.IsPointerOverGameObject())
                {
                    abilitySystemComponent.TargetConfirm();
                }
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
            character.AddMovementInput(input);
        }
        
        private void SwitchCharacter(int dir)
        {
            var characters = FindObjectsByType<RPGCharacter>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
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

            Possess(characters[index]);
        }

        private void OnCharacterChange()
        {
            abilitySystemComponent = character.GetAbilitySystemComponent();
            rpgUI.SetCharacter(character);
        }

        public override Camera GetCamera()
        {
            return CameraManager.Instance.main.GetCamera();
        }
    }
}