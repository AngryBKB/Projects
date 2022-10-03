using System.Collections.Generic;
using UnityEngine;
using Platformer.Gameplay;

namespace Platformer.Common
{
    [DisallowMultipleComponent]
    public abstract class CharacterBase : Pawn
    {
        [ReadOnly][SerializeField] private List<CharacterAbilityBase> abilities = new List<CharacterAbilityBase>();
        private CharacterControllerBase characterController;
        protected CharacterAnimator animator;
        private CharacterState state;
        protected Transform model;
        protected Vector3 originModelScale;

        public CharacterState State => state;
        public CharacterControllerBase CharacterController => characterController;

        protected override void Awake()
        {
            base.Awake();
            characterController = GetComponent<CharacterControllerBase>();
            state = CharacterState.Idle;
            animator = GetComponentInChildren<CharacterAnimator>();
            model = transform.Find("Model");
            originModelScale = model.localScale;
        }

        protected override void Start()
        {
            base.Start();
            if (animator)
            {
                animator.InitializeAnimatorParameters();
            }
        }        
        
        public override void SetSpawnDirection(Vector2 direction)
        {
            SetDirection(direction);
            characterController.SetMovementDirection(direction);
        }

        public virtual void SetDirection(Vector2 direction)
        {
            
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
            if (Time.timeScale == 0)
            {
                return;
            }

            EarlyProcessAbilities();
            ProcessAbilities();
            LateProcessAbilities();
            UpdateAnimatorParameters();
        }

        private void EarlyProcessAbilities()
        {
            foreach (var ability in abilities)
            {
                ability.EarlyProcessAbilities();
            }
        }
        
        private void ProcessAbilities()
        {
            foreach (var ability in abilities)
            {
                ability.ProcessAbilities(); 
            }
        }

        private void LateProcessAbilities()
        {
            foreach (var ability in abilities)
            {
                ability.LateProcessAbility();
            }
        }

        private void UpdateAnimatorParameters()
        {
            if (animator)
            {
                animator.UpdateAnimatorParameters();
            }
        }

        public virtual bool RegisterAbility(CharacterAbilityBase ability)
        {
            if (!abilities.Contains(ability))
            {
                abilities.Add(ability);
                return true;
            }

            return false;
        }

        public virtual bool UnregisterAbility(CharacterAbilityBase ability)
        {
            return abilities.Remove(ability);
        }

        public T FindAbility<T>() where T : CharacterAbilityBase
        {
            foreach (var ability in abilities)
            {
                if (ability is T t)
                {
                    return t;
                }
            }

            return null;
        }
        
        public void ChangeState(CharacterState newState)
        {
            state = newState;
        }
    }
}