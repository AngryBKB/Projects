using Framework.Gameplay;
using UnityEngine;

namespace Examples
{
    public class RPGCharacterMovement : PawnMovement
    {
        [SerializeField]
        private MotionComponent motionComponent;
        
        private float movementSpeed;
        private float turnRate;
        private Transform cachedTransform;
        
        private Quaternion targetRotation = Quaternion.identity;

        protected override void Awake()
        {
            base.Awake();
            cachedTransform = transform;
        }

        public override void Move(float deltaTime)
        {
            if (motionComponent.HasMotion())
            {
                motionComponent.Tick(deltaTime);
            }
            else
            {
                prevVelocity = velocity;

                var input = GetPendingInputVector();
            
                var currPosition = cachedTransform.position;
                velocity = input * movementSpeed;
            
                var position = currPosition + velocity * deltaTime;
            
                if (Vector3.SqrMagnitude(input) > 0)
                {
                    targetRotation = Quaternion.LookRotation(input, Vector3.up);
                }
            
                var currentRotation = Quaternion.RotateTowards(cachedTransform.rotation, targetRotation, turnRate * deltaTime);
                cachedTransform.SetPositionAndRotation(position, currentRotation);
            }

            ConsumeInputVector();
        }

        public void PlayMotion(MotionClip motionClip)
        {
            motionComponent.PlayMotion(motionClip);
        }

        public float GetMovementSpeed()
        {
            return movementSpeed;
        }

        public void SetMovementSpeed(float inMovementSpeed)
        {
            movementSpeed = inMovementSpeed;
        }

        public float GetTurnRate()
        {
            return turnRate;
        }

        public void SetTurnRate(float inTurnRate)
        {
            turnRate = inTurnRate;
        }
    }
}