using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimator : MonoBehaviour
    {
        [SerializeField]
        private string forward = "Forward";

        [SerializeField]
        private string turn = "Turn";

        public delegate void OnAnimatorIKDelegate(int layerIndex);

        public event OnAnimatorIKDelegate OnAnimatorIKEvent;

        private Animator animator;
        private int forwardID;
        private int turnID;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            forwardID = Animator.StringToHash(forward);
            turnID = Animator.StringToHash(turn);
        }

        public void SyncParameters(Character character, float dampTime, float deltaTime)
        {
            var movement = character.GetCharacterMovement();
            var moveDirection = movement.GetPendingInputVector(character.GetUp(), 1);
            moveDirection = character.transform.InverseTransformDirection(moveDirection);
            
            var forwardValue = 0f;
            var useRootMotion = movement.GetUseRootMotion();
            if (useRootMotion)
            {
                forwardValue = moveDirection.z;
            }
            else
            {
                var maxSpeed = movement.GetMaxSpeed();
                if (maxSpeed > 0)
                {
                    forwardValue = movement.GetSpeed() / maxSpeed;
                }
            }
            
            animator.SetFloat(forwardID, forwardValue, dampTime, deltaTime);
            animator.SetFloat(turnID, Mathf.Atan2(moveDirection.x, moveDirection.z), dampTime, deltaTime);
        }

        private void OnAnimatorIK(int layerIndex)
        {
            OnAnimatorIKEvent?.Invoke(layerIndex);
        }
    }
}