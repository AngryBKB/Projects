using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonCharacter : Character, IInteractor, IClimber, ICollector
    {
        [Header("Test Settings")]
        [SerializeField]
        private float sprintSpeed = 12;

        private readonly List<IInteractable> interactables = new List<IInteractable>();
        private Gravity gravity;
    
        private Transform model;
        private float savedMaxWalkSpeed;
        private Coroutine modelScaleCoroutine;
    
        protected override void Start()
        {
            base.Start();
            gravity = GetComponent<Gravity>();
            model = transform.Find("Model");
        }

        public override void Move(float deltaTime)
        {
            if (gravity != null)
            {
                var value = gravity.GetGravity(characterMovement.GetPosition());
                characterMovement.SetGravity(value);
            }
            
            base.Move(deltaTime);
            cameraTarget.CustomUpdate(deltaTime);
        }
    
        public void Sprint()
        {
            savedMaxWalkSpeed = characterMovement.GetMaxWalkSpeed();
            characterMovement.SetMaxWalkSpeed(sprintSpeed);
        }
    
        public void StopSprint()
        {
            characterMovement.SetMaxWalkSpeed(savedMaxWalkSpeed);
        }

        #region IInteractor

        public void Action(ref InputContext context)
        {
            for (var i = 0; i < interactables.Count; i++)
            {
                var interactable = interactables[i];
                if (interactable.destroyed)
                {
                    interactables.RemoveAt(i);
                    i -= 1;
                    continue;
                }
                
                if (!interactable.enabled || !interactable.CanInteract(this, in context))
                {
                    continue;
                }

                interactable.OnAction(this, ref context);
                if (context.isUsed)
                {
                    break;
                }
            }
        }

        public void Register(IInteractable interactable)
        {
            interactables.Add(interactable);
        }

        public void Unregister(IInteractable interactable)
        {
            interactables.Remove(interactable);
        }

        public bool HasInteractable(IInteractable interactable)
        {
            return interactables.Contains(interactable);
        }

        public void ShowInteraction()
        {
            for (var i = 0; i < interactables.Count; i++)
            {
                var interactable = interactables[i];
                if (interactable.destroyed)
                {
                    interactables.RemoveAt(i);
                    i -= 1;
                    continue;
                }
                
                if (!interactable.enabled)
                {
                    continue;
                }

                if (interactable.CanInteract(this))
                {
                    interactable.ShowInteraction(this);
                }
            }
        }
        #endregion
        
        public void SwitchScaleTest()
        {
            if (Mathf.Approximately(characterMovement.GetCharacterHeight(), 2))
            {
                characterMovement.SetCharacterRaidusAndHeight(0.05f, 0.2f);
                ModelScale(new Vector3(0.1f, 0.1f, 0.1f));
            }
            else
            {
                characterMovement.SetCharacterRaidusAndHeight(0.5f, 2);
                ModelScale(Vector3.one);
            }
        }
    
        protected override void OnCrouchStateChangeEvent(bool isCrouching, float height)
        {
            base.OnCrouchStateChangeEvent(isCrouching, height);
            var scale = model.localScale;
            scale.y = height / 2;
            ModelScale(scale);
        }

        private void ModelScale(Vector3 target, float time = 0.2f)
        {
            if (modelScaleCoroutine != null)
            {
                StopCoroutine(modelScaleCoroutine);
            }
            
            modelScaleCoroutine = StartCoroutine(ModelScaleCoroutine(target, time));
        }

        private IEnumerator ModelScaleCoroutine(Vector3 target, float time)
        {
            if (time > 0)
            {
                float current = 0;
                var now = model.localScale;
                while (current < time)
                {
                    current += Time.deltaTime;
                    model.localScale = Vector3.LerpUnclamped(now, target, current / time);
                    yield return null;
                }
            }

            model.localScale = target;
            modelScaleCoroutine = null;
        }
    
        public override Vector3 GetGravity()
        {
            return gravity.GetGravity(characterMovement.GetPosition());
        }

        public virtual Vector3 GetGravity(Vector3 position)
        {
            return gravity.GetGravity(position);
        }
    
        public override Transform GetFollow()
        {
            return transform.Find("Model/Follow");
        }

        #region Climber

        public bool IsClimbing()
        {
            return ((ThirdPersonCharacterMovement)characterMovement).IsClimbing();
        }
        
        public void StartClimb(Climbable climbable)
        {
            ((ThirdPersonCharacterMovement)characterMovement).StartClimb(climbable);
        }

        public void EndClimb()
        {
            ((ThirdPersonCharacterMovement)characterMovement).EndClimb();
        }

        #endregion
    }
}
