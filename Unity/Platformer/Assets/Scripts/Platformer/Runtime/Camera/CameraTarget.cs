using UnityEngine;

namespace Platformer
{
    public class CameraTarget : MonoBehaviour
    {
        [SerializeField]
        private Transform follow;

        [SerializeField]
        private Vector3 damping;

        [SerializeField]
        private Vector3 deadZone;

        [SerializeField]
        private Vector3 softZone;

        private Transform cachedTransform;
        private Vector3 velocity;
        
#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            damping.x = Mathf.Max(damping.x, 0);
            damping.y = Mathf.Max(damping.y, 0);
            damping.z = Mathf.Max(damping.z, 0);

            deadZone.x = Mathf.Max(deadZone.x, 0);
            deadZone.y = Mathf.Max(deadZone.y, 0);
            deadZone.z = Mathf.Max(deadZone.z, 0);
            
            softZone.x = Mathf.Max(softZone.x, deadZone.x);
            softZone.y = Mathf.Max(softZone.y, deadZone.y);
            softZone.z = Mathf.Max(softZone.z, deadZone.z);
        }
#endif

        protected virtual  void Start()
        {
            cachedTransform = transform;
            velocity = Vector3.zero;
            follow = FindObjectOfType<Character>().GetFollow();
        }

        protected virtual void LateUpdate()
        {
            var position = cachedTransform.position;
            var delta = follow.position - position;
            delta = cachedTransform.InverseTransformVector(delta);

            var move = Vector3.zero;
            move.x = Damp(delta.x, deadZone.x, softZone.x, damping.x);
            move.y = Damp(delta.y, deadZone.y, softZone.y, damping.y);
            move.z = Damp(delta.z, deadZone.z, softZone.z, damping.z);

            cachedTransform.position = position + cachedTransform.TransformVector(move);
            //cachedTransform.rotation = follow.rotation;
        }

        private static float Damp(float value, float dead, float soft, float time)
        {
            var temp = Mathf.Abs(value);
            if (temp > dead)
            {
                if (temp >= soft)
                {
                    if (value > 0)
                    {
                        return temp - soft;
                    }

                    return soft - temp;
                }

                var t = (temp - dead) / (soft - dead);
                t = (1 - t) * (1 - t);
                value -= Mathf.Sign(value) * dead;
                return Mathf.Lerp(0, value, Time.deltaTime * time * t);
            }

            return 0;
        }

        public virtual Vector3 GetPosition()
        {
            return cachedTransform.position;
        }

        public virtual Quaternion GetRotation()
        {
            return cachedTransform.rotation;
        }
    }
}