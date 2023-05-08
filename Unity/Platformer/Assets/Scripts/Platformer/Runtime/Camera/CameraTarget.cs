using UnityEngine;

namespace Platformer
{
    public class CameraTarget : MonoBehaviour
    {
        [SerializeField]
        protected UpdateMethod updateMethod = UpdateMethod.LateUpdate;
        
        [Header("Follow Settings")]
        [SerializeField]
        protected Transform follow;

        [SerializeField]
        protected Vector3 offset;

        [SerializeField]
        protected Vector3 speed = Vector3.one;

        [SerializeField]
        protected Vector3 deadZone;

        [SerializeField]
        protected Vector3 softZone;
        
        [Header("Orbit Settings")]
        [SerializeField]
        protected bool canOrbit = true;
        
        [SerializeField]
        protected Vector3 forward = Vector3.forward;
        
        [SerializeField]
        protected RotatorDamp rotatorDamp = new RotatorDamp()
        {
            pitch = new SmoothDamp()
            {
                time = 0.2f
            },
            yaw = new SmoothDamp()
            {
                time = 0.2f
            },
            roll = new SmoothDamp()
            {
                time = 0.2f
            }
        };
        
        [SerializeField, Range(-89, 89)]
        protected float minPitchAngle = -30;
        
        [SerializeField, Range(-89, 89)]
        protected float maxPitchAngle = 85;
        
        [SerializeField]
        protected bool inversePitchInput;
        
        [SerializeField]
        protected bool inverseYawInput;
        
        [SerializeField]
        protected bool inverseRollInput;

        protected Transform cachedTransform;
        
#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            speed.x = Mathf.Max(speed.x, 0);
            speed.y = Mathf.Max(speed.y, 0);
            speed.z = Mathf.Max(speed.z, 0);

            deadZone.x = Mathf.Max(deadZone.x, 0);
            deadZone.y = Mathf.Max(deadZone.y, 0);
            deadZone.z = Mathf.Max(deadZone.z, 0);
            
            softZone.x = Mathf.Max(softZone.x, deadZone.x);
            softZone.y = Mathf.Max(softZone.y, deadZone.y);
            softZone.z = Mathf.Max(softZone.z, deadZone.z);
            
            maxPitchAngle = Mathf.Max(maxPitchAngle, minPitchAngle);
        }
#endif

        protected virtual void Start()
        {
            cachedTransform = transform;
            rotatorDamp.Set(cachedTransform.rotation);
        }

        private void Update()
        {
            if (updateMethod == UpdateMethod.Update)
            {
                OnUpdate(Time.deltaTime);
            }
        }

        private void LateUpdate()
        {
            if (updateMethod == UpdateMethod.LateUpdate)
            {
                OnUpdate(Time.deltaTime);
            }
        }

        public void CustomUpdate(float deltaTime)
        {
            if (updateMethod == UpdateMethod.Custom)
            {
                OnUpdate(deltaTime);
            }
        }

        protected virtual void OnUpdate(float deltaTime)
        {
            rotatorDamp.Smooth();
            var position = UpdatePosition(deltaTime);
            var rotation = UpdateRotation(deltaTime);
            cachedTransform.SetPositionAndRotation(position, rotation);
        } 

        protected virtual Vector3 UpdatePosition(float deltaTime)
        {
            var position = cachedTransform.position;
            var delta = follow.position + follow.rotation * offset - position;
            delta = follow.InverseTransformVector(delta);

            var move = Vector3.zero;
            move.x = Damp(delta.x, speed.x, deltaTime, deadZone.x, softZone.x);
            move.y = Damp(delta.y, speed.y, deltaTime, deadZone.y, softZone.y);
            move.z = Damp(delta.z, speed.z, deltaTime, deadZone.z, softZone.z);

            position += follow.TransformVector(move);
            return position;
        }

        protected virtual Quaternion UpdateRotation(float deltaTime)
        {
            var up = follow.up;
            forward = Vector3.Normalize(Vector3.ProjectOnPlane(forward, up));
            var rotation = Quaternion.LookRotation(forward, up) * rotatorDamp.Quaternion();
            return rotation;
        }

        protected static float Damp(float value, float speed, float deltaTime, float dead = 0, float soft = 0)
        {
            var temp = Mathf.Abs(value);
            if (temp > dead)
            {
                if (temp > soft)
                {
                    if (value > 0)
                    {
                        return temp - soft * 0.99f;
                    }
                
                    return soft * 0.99f - temp;
                }
                
                if (value > 0)
                {
                    value -= dead;
                }
                else
                {
                    value += dead;
                }
                
                if (Mathf.Abs(value) <= 0.0001f || speed <= 0.0001f)
                {
                    return value;
                }
                
                return Mathf.Lerp(0, value, deltaTime * speed);
            }

            return 0;
        }
        
        public void AddPitch(float value)
        {
            if (!canOrbit)
            {
                return;
            }
            
            if (inversePitchInput)
            {
                value *= -1;
            }
            
            var pitch = rotatorDamp.pitch.target;
            value = Mathf.Clamp(value, minPitchAngle - pitch, maxPitchAngle - pitch);
            rotatorDamp.AddPitch(value);
        }
        
        public void AddYaw(float value)
        {
            if (!canOrbit)
            {
                return;
            }
            
            if (inverseYawInput)
            {
                value *= -1;
            }
            
            rotatorDamp.AddYaw(value);
        }

        public void AddRoll(float value)
        {
            if (!canOrbit)
            {
                return;
            }

            if (inverseRollInput)
            {
                value *= -1;
            }
            
            rotatorDamp.AddRoll(value);
        }

        public virtual Vector3 GetPosition()
        {
            return cachedTransform.position;
        }

        public virtual Quaternion GetRotation()
        {
            return cachedTransform.rotation;
        }
        
        public virtual void SetRotation(Quaternion value, bool sync = false)
        {
            rotatorDamp.Set(value);
            if (sync)
            {
                rotatorDamp.Sync();
            }
        }

        public Transform GetFollow()
        {
            return follow;
        }

        public virtual void SetFollow(Transform value)
        {
            follow = value;
        }
        
        public Vector3 GetOffset()
        {
            return offset;
        }
        
        public void SetOffset(Vector3 value)
        {
            offset = value;
        }

        public Vector3 GetForward()
        {
            return forward;
        }

        public void SetForward(Vector3 value)
        {
            forward = value;
        }

        public bool GetCanOrbit()
        {
            return canOrbit;
        }

        public void SetCanOrbit(bool value)
        {
            canOrbit = value;
        }
    }
}