using UnityEngine;

namespace Platformer
{
    public class ThirdPersonCameraTarget : CameraTarget
    {
        private CharacterMovement characterMovement;
        
        protected override Vector3 UpdatePosition(float deltaTime)
        {
            var position = cachedTransform.position;
            var delta = follow.position + follow.rotation * offset - position;
            delta = cachedTransform.InverseTransformVector(delta);

            var move = Vector3.zero;
            move.x = Damp(delta.x, speed.x, deltaTime, deadZone.x, softZone.x);
            if (characterMovement.IsFalling())
            {
                if (Mathf.Abs(delta.y) > softZone.y)
                {
                    if (delta.y > 0)
                    {
                        delta.y -= softZone.y;
                    }
                    else
                    {
                        delta.y += softZone.y;
                    }
                    
                    move.y = Damp(delta.y, speed.y, deltaTime);
                }
            }
            else
            {
                move.y = Damp(delta.y, speed.y, deltaTime, deadZone.y, softZone.y);
            }
            
            move.z = Damp(delta.z, speed.z, deltaTime, deadZone.z, softZone.z);

            position += cachedTransform.TransformVector(move);
            return position;
        }

        public override void SetFollow(Transform value)
        {
            base.SetFollow(value);
            characterMovement = value.GetComponentInParent<CharacterMovement>();
        }
    }
}