using Framework.Gameplay;
using UnityEngine;

namespace Examples
{
    public class RPGCharacterMovement : PawnMovement
    {
        private float moveSpeed;
        private float rotateSpeed;
        private Transform cachedTransform;
        
        private Quaternion targetRotation = Quaternion.identity;

        protected override void Awake()
        {
            base.Awake();
            cachedTransform = transform;
        }

        public override void Move(float deltaTime)
        {
            prevVelocity = velocity;

            var input = GetPendingInputVector();
            
            var currPosition = cachedTransform.position;
            velocity = input * moveSpeed;
            
            var position = currPosition + velocity * deltaTime;
            
            if (Vector3.SqrMagnitude(input) > 0)
            {
                targetRotation = Quaternion.LookRotation(input, Vector3.up);
            }
            
            var currentRotation = Quaternion.RotateTowards(cachedTransform.rotation, targetRotation, rotateSpeed * deltaTime);
            cachedTransform.SetPositionAndRotation(position, currentRotation);

            ConsumeInputVector();
        }

        public float GetMoveSpeed()
        {
            return moveSpeed;
        }

        public void SetMoveSpeed(float inMoveSpeed)
        {
            moveSpeed = inMoveSpeed;
        }

        public float GetRotateSpeed()
        {
            return rotateSpeed;
        }

        public void SetRotateSpeed(float inRotateSpeed)
        {
            rotateSpeed = inRotateSpeed;
        }
    }
}