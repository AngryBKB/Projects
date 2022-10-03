using UnityEngine;

namespace Platformer.Common
{
    public class CharacterAnimator : MonoBehaviour
    {
        [ReadOnly] [SerializeField] private Animator animator;
        private CharacterBase character;
        public string groundedAnimationName = "Grounded";
        public string idleAnimationName = "Idle";
        public string walkingAnimationName = "Walking";
        public string jumpingAnimationName = "Jumping";
        public string fallingAnimationName = "Falling";
        public string horizontalSpeedAnimationName = "HorizontalSpeed";
        public string verticalSpeedAnimationName = "VerticalSpeed";
        
        private int groundedAnimationParameter;
        private int idleAnimationParameter;
        private int walkingAnimationParameter;
        private int jumpingAnimationParameter;
        private int fallingAnimationParameter;
        private int horizontalSpeedAnimationParameter;
        private int verticalSpeedAnimationParameter;
        
        private void Awake()
        {
            character = GetComponent<CharacterBase>();
            animator = GetComponentInChildren<Animator>();
        }

        public void InitializeAnimatorParameters()
        {
            groundedAnimationParameter = Animator.StringToHash(groundedAnimationName);
            idleAnimationParameter = Animator.StringToHash(idleAnimationName);
            walkingAnimationParameter = Animator.StringToHash(walkingAnimationName);
            jumpingAnimationParameter = Animator.StringToHash(jumpingAnimationName);
            fallingAnimationParameter = Animator.StringToHash(fallingAnimationName);
            horizontalSpeedAnimationParameter = Animator.StringToHash(horizontalSpeedAnimationName);
            verticalSpeedAnimationParameter = Animator.StringToHash(verticalSpeedAnimationName);
        }

        public void UpdateAnimatorParameters()
        {
            animator.SetBool(groundedAnimationParameter, character.CharacterController.State.isGrounded);
            animator.SetBool(idleAnimationParameter, character.State == CharacterState.Idle);
            animator.SetBool(walkingAnimationParameter, character.State == CharacterState.Walking);
            animator.SetBool(jumpingAnimationParameter, character.State == CharacterState.Jumping);
            animator.SetBool(fallingAnimationParameter, character.State == CharacterState.Falling);
            animator.SetFloat(horizontalSpeedAnimationParameter, character.CharacterController.Speed.x);
            animator.SetFloat(verticalSpeedAnimationParameter, character.CharacterController.Speed.y);
        }
    }
}