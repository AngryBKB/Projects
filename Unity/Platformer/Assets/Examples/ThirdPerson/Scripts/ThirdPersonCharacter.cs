using UnityEngine;

namespace Platformer.Example
{
    public class ThirdPersonCharacter : Character
    {
        [Header("Test Settings")]
        [SerializeField]
        private float sprintSpeed = 12;
    
        private Gravity gravity;
    
        private Transform model;
        private Transform follow;
        private float savedMaxWalkSpeed;
    
        protected override void Awake()
        {
            base.Awake();
            gravity = GetComponent<Gravity>();
            model = transform.Find("Model");
            follow = model.Find("Follow");
        }

        public override void Move(float deltaTime)
        {
            if (gravity != null)
            {
                var value = gravity.GetGravity(characterMovement.GetPosition());
                characterMovement.SetGravity(value);
            }
            
            base.Move(deltaTime);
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
        
        private void SwitchScale()
        {
            var targetScale = 1f;
            if (Mathf.Approximately(model.localScale.x, 1))
            {
                targetScale = 0.1f;
            }
    
            model.localScale = new Vector3(targetScale, targetScale, targetScale);
            if (Mathf.Approximately(targetScale, 1))
            {
                characterMovement.SetCapsuleDimensions(0.5f, 2);
            }
            else
            {
                characterMovement.SetCapsuleDimensions(0.05f, 0.2f);
            }
            
            //thirdPersonCamera.SetFollowScale(targetScale);
        }
    
        protected override void OnCrouchStateChangeEvent(bool isCrouching, float height)
        {
            base.OnCrouchStateChangeEvent(isCrouching, height);
            model.localScale = new Vector3(1, height / 2, 1);
        }
    
        public override Vector3 GetGravity()
        {
            return gravity.GetGravity(characterMovement.GetPosition());
        }
    
        public Transform GetFollow()
        {
            return follow;
        }
    
        public void SetFollowRotation(Quaternion rotation)
        {
            follow.rotation = rotation;
        }
    }
}
