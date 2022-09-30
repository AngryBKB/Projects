using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    public class Character2D : MonoBehaviour
    {
        #region Components

        private CharacterController2D controller;
        private Transform model;

        #endregion

        #region Parameters
        
        public Direction2 spawnDirection = Direction2.Right;
        public Vector3 flipScale;

        #endregion

        private Vector3 originModelScale;

        private void Awake()
        {
            model = transform.Find("Model");
            originModelScale = model.localScale;
        }

        // Start is called before the first frame update
        private void Start()
        {
            controller = GetComponent<CharacterController2D>();
            controller.SetMovementDirection(spawnDirection);
            FlipModel();
        }

        // Update is called once per frame
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                const int h = 3;
                controller.SetVerticalForce(Mathf.Sqrt(2f * h * Mathf.Abs(controller.getParameters.gravity)));
            }

            var horizontal = Input.GetAxis("Horizontal");
            controller.SetHorizontalForce(Mathf.Lerp(controller.Speed.x, horizontal * 6, Time.deltaTime * 20));
            FlipModel();
        }

        private void FlipModel()
        {
            if (controller.MovementDirection == Direction2.Left)
            {
                model.localScale = flipScale;
            }
            else
            {
                model.localScale = originModelScale;
            }
        }
    }
}

