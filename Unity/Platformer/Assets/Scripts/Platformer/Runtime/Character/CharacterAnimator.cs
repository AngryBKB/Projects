using UnityEngine;

namespace Platformer
{
    public class CharacterAnimator : MonoBehaviour
    {
        [SerializeField]
        protected Character character;
        
        [SerializeField]
        protected Animator animator;
        
        public bool isInTransition
        {
            get
            {
                return IsInTransition(0);
            }
        }

        public virtual bool IsInTransition(int layerIndex)
        {
            return animator.IsInTransition(layerIndex);
        }

        protected virtual void Awake()
        {
            character.onMoveEvent.AddListener(OnCharacterMove);

            var movement = character.GetCharacterMovement();
            movement.onMovementModeChanged.AddListener(OnMovementModeChange);
            movement.onCrouchStateChanged.AddListener(OnCrouchStateChange);
        }

        protected virtual void OnEnable()
        {
            OnCharacterUpdate();
        }

        protected virtual void OnMovementModeChange(MovementMode prevMovementMode, int prevCustomMovementMode)
        {
            OnCharacterUpdate();
        }
        
        protected virtual void OnCrouchStateChange(bool isCrouching, float height)
        {
            OnCharacterUpdate();
        }

        protected virtual void OnCharacterUpdate()
        {
        }

        public virtual void OnCharacterMove(float deltaTime)
        {
        }

        protected virtual void OnDisable()
        {
        }

        protected virtual void OnDestroy()
        {
            if (character != null)
            {
                character.onMoveEvent.RemoveListener(OnCharacterMove);

                var movement = character.GetCharacterMovement();
                if (movement != null)
                {
                    movement.onMovementModeChanged.RemoveListener(OnMovementModeChange);
                    movement.onCrouchStateChanged.RemoveListener(OnCrouchStateChange);
                }
            }
        }

        public Character GetCharacter()
        {
            return character;
        }

        public CharacterMovement GetCharacterMovement()
        {
            return character.GetCharacterMovement();
        }
    }
}