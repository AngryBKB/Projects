using UnityEngine;

namespace Platformer.Example
{
    public class FlipPlatform : Volume
    {
        [SerializeField]
        private float flipTime = 0.5f;
        
        private float time;
        private float current;
        private float from;
        private float to;
        private Transform platform;

        protected override void Start()
        {
            base.Start();
            platform = transform.Find("Platform");
            current = platform.localRotation.eulerAngles.z;
            to = current;
            from = to - 180;
        }
        
        public void OnJump()
        {
            var temp = from;
            from = to;
            to = temp;
            time = Mathf.Abs(current - from) / 180;
        }

        public void OnUpdate(float deltaTime)
        {
            if (Mathf.Approximately(current, to))
            {
                return;
            }

            time += deltaTime;
            current = Mathf.Lerp(from, to, time / flipTime);
            platform.localRotation = Quaternion.Euler(0, 0, current);
        }
    }
}