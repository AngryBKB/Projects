using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    public class Character2D : CharacterBase
    {
        #region Components

        private CharacterController2D controller;
        private Transform model;

        #endregion

        #region Parameters
        
        public Direction2 defaultDirection = Direction2.Right;
        public Vector3 flipScale;

        #endregion

        private Direction2 faceDirection;
        public Direction2 FaceDirection => faceDirection;
        private Vector3 originModelScale;

        private void Awake()
        {
            controller = GetComponent<CharacterController2D>();
            model = transform.Find("Model");
            originModelScale = model.localScale;
            faceDirection = defaultDirection;
        }

        // Start is called before the first frame update
        private void Start()
        {
            controller.SetMovementDirection(faceDirection);
            FlipModel(faceDirection);
        }

        // Update is called once per frame
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (Input.GetKey(KeyCode.S) && controller.state.isOnOneWayPlatform)
                {
                    controller.DisableCollisionsWithOneWayPlatforms(0.2f);
                }
                else
                {
                    const int h = 3;
                    controller.SetVerticalForce(Mathf.Sqrt(2f * h * Mathf.Abs(controller.getParameters.gravity)));
                    
                    controller.DetachMovingPlatforms();
                    controller.DisableCollisionsWithMovingPlatforms(0.05f);
                }
            }

            var horizontal = Input.GetAxis("Horizontal");
            controller.SetHorizontalForce(Mathf.Lerp(controller.Speed.x, horizontal * 6, Time.deltaTime * 20));
            if (horizontal < 0 || horizontal > 0)
            {
                FlipModel((Direction2)Mathf.Sign(horizontal));
            }
        }

        public override void SetSpawnDirection(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) > 0.001)
            {
                var dir = (Direction2)Mathf.Sign(direction.x);
                FlipModel(dir);

            }
        }

        private void FlipModel(Direction2 direction)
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

