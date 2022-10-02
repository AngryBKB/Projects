using Platformer.Common;
using Platformer.Gameplay;
using UnityEngine;

namespace Platformer2D
{
    [RequireComponent(typeof(CharacterController2D))]
    public class Character2D : CharacterBase
    {
        #region Components

        private CharacterController2D characterController;

        #endregion

        #region Parameters
        
        public Direction2 defaultDirection = Direction2.Right;
        public Vector3 flipScale = Vector3.one;

        #endregion

        private Direction2 faceDirection;
        public Direction2 FaceDirection => faceDirection;
        public CharacterController2D CharacterController => characterController;

        protected override void Awake()
        {
            base.Awake();
            characterController = GetComponent<CharacterController2D>();
            faceDirection = defaultDirection;
        }

        // Start is called before the first frame update
        protected override void Start()
        {
            base.Start();
            characterController.SetMovementDirection(faceDirection);
            FlipModel(faceDirection);
        }

        // Update is called once per frame
        private void Update()
        {
            if (Time.timeScale == 0)
            {
                return;
            }

            EarlyProcessAbilities();
            ProcessAbilities();
            LateProcessAbilities();
        }

        private void EarlyProcessAbilities()
        {
            foreach (var ability in abilities)
            {
                ability.EarlyProcessAbilities();
            }
        }
        
        private void ProcessAbilities()
        {
            foreach (var ability in abilities)
            {
                ability.ProcessAbilities(); 
            }
        }

        private void LateProcessAbilities()
        {
            foreach (var ability in abilities)
            {
                ability.LateProcessAbilities();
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

