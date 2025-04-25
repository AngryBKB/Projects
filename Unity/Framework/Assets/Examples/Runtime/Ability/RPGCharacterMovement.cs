using Framework.Gameplay;
using UnityEngine;

namespace Examples
{
    public class RPGCharacterMovement : PawnMovement
    {
        [SerializeField]
        private MotionSystemComponent motionSystemComponent;
        
        private float movementSpeed;
        private float turnRate;
        private bool blockedMovement;
        private bool blockedTurn;
        private Transform cachedTransform;
        
        private Quaternion targetRotation = Quaternion.identity;

        protected override void Awake()
        {
            base.Awake();
            cachedTransform = transform;
        }

        public override void Move(float deltaTime)
        {
            if (motionSystemComponent.HasMotion())
            {
                motionSystemComponent.Tick(deltaTime);
            }
            else
            {
                prevVelocity = velocity;

                var input = GetPendingInputVector();
            
                var currPosition = cachedTransform.position;

                Vector3 position;
                if (blockedMovement)
                {
                    velocity = Vector3.zero;
                    position = currPosition;
                }
                else
                {
                    velocity = input * movementSpeed;
                    position = currPosition + velocity * deltaTime;
                }

                var currRotation = cachedTransform.rotation;

                Quaternion rotation;
                if (blockedTurn)
                {
                    rotation = currRotation;
                    targetRotation = currRotation;
                }
                else
                {
                    if (Vector3.SqrMagnitude(input) > 0)
                    {
                        targetRotation = Quaternion.LookRotation(input, Vector3.up);
                    }

                    rotation = Quaternion.RotateTowards(currRotation, targetRotation, turnRate * deltaTime);
                }
            
                cachedTransform.SetPositionAndRotation(position, rotation);
            }

            ConsumeInputVector();
        }

        public void PlayMotion(MotionClip motionClip)
        {
            motionSystemComponent.PlayMotion(motionClip);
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

        public void SetBlockMovement(bool isBlocked)
        {
            blockedMovement = isBlocked;
        }

        public void SetBlockTurn(bool isBlocked)
        {
            blockedTurn = isBlocked;
        }
    }
}