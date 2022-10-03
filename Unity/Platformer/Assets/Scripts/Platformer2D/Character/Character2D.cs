using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    [RequireComponent(typeof(CharacterController2D))]
    public class Character2D : CharacterBase
    {
        #region Parameters
        
        public Direction2 defaultDirection = Direction2.Right;
        public Vector3 flipScale = Vector3.one;

        #endregion

        private Direction2 faceDirection;
        public Direction2 FaceDirection => faceDirection;

        protected override void Awake()
        {
            base.Awake();
            faceDirection = defaultDirection;
        }

        // Start is called before the first frame update
        protected override void Start()
        {
            base.Start();
            FlipModel(faceDirection);
        }

        public override void SetSpawnDirection(Vector2 direction)
        {
            base.SetSpawnDirection(direction);
            if (Mathf.Abs(direction.x) > 0.0001)
            {
                var dir = (Direction2)Mathf.Sign(direction.x);
                FlipModel(dir);
            }
        }

        public void FlipModel(Direction2 direction)
        {
            if (direction == faceDirection)
            {
                return;
            }

            faceDirection = direction;
            FlipModel();
        }

        private void FlipModel()
        {
            model.localScale = Vector3.Scale(model.localScale, flipScale);
        }
    }
}

