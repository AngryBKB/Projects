using System;
using UnityEngine;
using Framework.Gameplay;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Game;
using Framework.GameplayAbilities;
using UnityEngine.InputSystem;

namespace Examples
{
    public class RPGPlayerController : PlayerController
    {
        [SerializeField]
        private RPGUI rpgUI;

        private RPGUnit unit;
        private AbilitySystemComponent abilitySystemComponent;

        private readonly List<Key> activateKeyCodes = new List<Key>(4)
        {
            Key.Digit1,
            Key.Digit2,
            Key.Digit3,
            Key.Digit4
        };

        protected override void Start()
        {
            base.Start();
            
            var newUnit = FindObjectOfType<RPGUnit>();
            Possess(newUnit);

            if (GameApplication.hasInstance)
            {
                var canvas = rpgUI.GetComponentInParent<Canvas>().rootCanvas;

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = GameContext.ui.uiRoot.GetUICamera();

                var layer = UIRoot.firstDesignLayer;
                canvas.planeDistance = layer.planeDistance;
                canvas.sortingOrder = layer.sortingOrder;
            }
        }

        public override void Possess(Pawn inPawn)
        {
            base.Possess(inPawn);
            unit = (RPGUnit)inPawn;
            OnUnitChange();
        }

        private void Update()
        {
            var count = activateKeyCodes.Count;
            for (var i = 0; i < count; i++)
            {
                if (ExampleInput.KeyPressed(activateKeyCodes[i]))
                {
                    unit.TryActivateAbilityByIndex(i);
                    break;
                }
            }
            
            if (ExampleInput.LeftMousePressed)
            {
                if (!EventSystem.current.IsPointerOverGameObject())
                {
                    abilitySystemComponent.TargetConfirm();
                }
            }
            else if (ExampleInput.RightMousePressed || ExampleInput.KeyPressed(Key.S))
            {
                abilitySystemComponent.TargetCancel();
            }
            
            if (ExampleInput.KeyPressed(Key.Q))
            {
                SwitchUnit(-1);
            }
            else if (ExampleInput.KeyPressed(Key.E))
            {
                SwitchUnit(1);
            }
            
            Move();
        }

        private void Move()
        {
            var input = new Vector3(ExampleInput.Horizontal, 0, ExampleInput.Vertical);
            input = Vector3.ClampMagnitude(input, 1);
            unit.AddMovementInput(input);
        }
        
        private void SwitchUnit(int dir)
        {
            var units = FindObjectsByType<RPGUnit>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
            var index = Array.IndexOf(units, unit);
            if (index < 0)
            {
                index = 0;
            }
            else
            {
                var end = units.Length - 1;
                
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

            Possess(units[index]);
        }

        private void OnUnitChange()
        {
            abilitySystemComponent = unit.GetAbilitySystemComponent();
            rpgUI.SetUnit(unit);
        }

        public override Camera GetCamera()
        {
            if (CameraManager.hasInstance)
            {
                return CameraManager.Instance.main.GetCamera();
            }

            return Camera.main;
        }
    }
}