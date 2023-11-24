using UnityEngine;
using UnityEngine.Events;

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
        protected Vector3 offset = Vector3.zero;

        [SerializeField]
        protected Vector3 speed = Vector3.one;

        [SerializeField]
        protected Vector3 deadZone = Vector3.zero;

        [SerializeField]
        protected Vector3 softZone = Vector3.zero;
        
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
                time = 0.2f,
                current = 30,
                target = 45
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
        
        [SerializeField]
        protected float rotateSpeed = 20;
        
        [SerializeField]
        protected float rotateRateSpeed = 200;
        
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

        [SerializeField]
        public UnityEvent<Transform> onFollowChange;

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
            if (follow == null)
            {
                return;
            }
            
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
                        return value - soft * 0.99f;
                    }
                
                    return value + soft * 0.99f;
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
            AddPitchInternal(value * rotateSpeed);
        }
        
        public void AddPitchRate(float value)
        {
            AddPitchInternal(value * rotateRateSpeed);
        }

        private void AddPitchInternal(float value)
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
            AddYawInternal(value * rotateSpeed);
        }

        public void AddYawRate(float value)
        {
            AddYawInternal(value * rotateRateSpeed);
        }
        
        private void AddYawInternal(float value)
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
            AddRollInternal(value * rotateSpeed);
        }

        public void AddRollRate(float value)
        {
            AddRollInternal(value * rotateRateSpeed);
        }
        
        private void AddRollInternal(float value)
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
            if (follow == value)
            {
                return;
            }

            var prevFollow = follow;
            follow = value;
            onFollowChange?.Invoke(prevFollow);
        }
        
        public Vector3 GetOffset()
        {
            return offset;
        }
        
        public void SetOffset(Vector3 value)
        {
            offset = value;
        }

        public Vector3 GetFollowSpeed()
        {
            return speed;
        }
        
        public void SetFollowSpeed(Vector3 value)
        {
            speed = value;
        }

        public Vector3 GetDeadZone()
        {
            return deadZone;
        }
        
        public void SetDeadZone(Vector3 value)
        {
            deadZone = value;
        }

        public Vector3 GetSoftZone()
        {
            return softZone;
        }
        
        public void SetSoftZone(Vector3 value)
        {
            softZone = value;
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