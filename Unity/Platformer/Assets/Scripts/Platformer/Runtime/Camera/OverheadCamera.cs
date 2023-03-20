using UnityEngine;

namespace Platformer
{
    public class OverheadCamera : PlayerCamera
    {
        [SerializeField]
        private float moveSpeed = 5;

        protected override void Start()
        {
            base.Start();
            Cursor.lockState = CursorLockMode.Confined;
        }

        public void Move(Direction4 direction)
        {
            if (direction == 0)
            {
                return;
            }

            var move = Vector3.zero;
            if ((direction & Direction4.Up) != 0)
            {
                move += Vector3.forward;
            }
            
            if ((direction & Direction4.Down) != 0)
            {
                move += Vector3.back;
            }
            
            if ((direction & Direction4.Left) != 0)
            {
                move += Vector3.left;
            }
            
            if ((direction & Direction4.Right) != 0)
            {
                move += Vector3.right;
            }

            cachedTransform.localPosition += Time.deltaTime * moveSpeed * move;
        }

        public override void OnZoom(float value)
        {
            
        }
    }
}
