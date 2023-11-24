using UnityEngine;

namespace Platformer.Example
{
    public class CharacterUnityAnimator : CharacterAnimator
    {
        [SerializeField]
        private string forward = "Forward";

        [SerializeField]
        private string turn = "Turn";

        private int forwardID;
        private int turnID;

        protected override void Awake()
        {
            base.Awake();
            forwardID = Animator.StringToHash(forward);
            turnID = Animator.StringToHash(turn);
        }
        
        public override void OnCharacterMove(float deltaTime)
        {
            var movement = character.GetCharacterMovement();
            var moveDirection = movement.GetDesiredVelocity();
            moveDirection = character.transform.InverseTransformDirection(moveDirection);
            
            var forwardValue = 0f;
            var useRootMotion = movement.GetUseRootMotion();
            if (useRootMotion)
            {
                forwardValue = Mathf.Clamp01(Vector3.Magnitude(moveDirection)); //moveDirection.z;
            }
            else
            {
                var maxSpeed = movement.GetMaxSpeed();
                if (maxSpeed > 0)
                {
                    forwardValue = movement.GetLateralSpeed() / maxSpeed;
                }
            }
            
            animator.SetFloat(forwardID, forwardValue, 0.1f, deltaTime);
            animator.SetFloat(turnID, Mathf.Atan2(moveDirection.x, moveDirection.z), 0.1f, deltaTime);
        }
    }
}