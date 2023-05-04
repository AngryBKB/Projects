using UnityEngine;

namespace Platformer.Example
{
    public class Door : Switchable
    {
        [SerializeField]
        private Transform target;

        [SerializeField]
        private float time = 0.2f;
        
        private float now;
        private float from;
        private float curr;
        private float to;

        private void Start()
        {
            curr = transform.localRotation.eulerAngles.y;
            to = curr;
        }

        public override void OnSwitch(bool isOn)
        {
            base.OnSwitch(isOn);

            from = to;
            to = isOn ? 0 : 90;
            now = Mathf.Abs(curr - from) / 90f;
        }

        private void FixedUpdate()
        {
            if (Mathf.Approximately(curr, to))
            {
                return;
            }
            
            now += Time.deltaTime;
            curr = Mathf.Lerp(from, to, now / time);
            target.localRotation = Quaternion.Euler(0, curr, 0);
        }
    }
}