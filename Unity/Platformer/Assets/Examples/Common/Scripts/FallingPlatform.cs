using System;
using UnityEngine;

namespace Platformer.Example
{
    public class FallingPlatform : KinematicPlatform, ICharacterAttacher
    {
        [SerializeField] private float fallSpeed = 3;
        [SerializeField] private float thresholdTime = 2;
        [SerializeField] private float fallingTime = 3;
        [SerializeField] private float respawnTime = 5;

        private float time;
        private State state;
        private Vector3 cachedPosition;
        private Character lastCharacter;

        private enum State
        {
            Normal,
            Falling,
            Respawning
        }

        public int attachedNum
        {
            get;
            private set;
        }

        protected override void Awake()
        {
            base.Awake();
            state = State.Normal;
            cachedPosition = transform.position;
        }

        public void OnCharacterAttach(Character character)
        {
            attachedNum += 1;
            lastCharacter = character;
            
            if (attachedNum == 1 && state == State.Normal)
            {
                time = thresholdTime;
            }
        }

        public void OnCharacterDetach(Character character)
        {
            attachedNum -= 1;
            if (attachedNum == 0 && state == State.Normal)
            {
                time = 0;
                lastCharacter = null;
            }
        }

        private void FixedUpdate()
        {
            switch (state)
            {
                case State.Normal:
                    if (attachedNum > 0)
                    {
                        time -= Time.deltaTime;
                        if (time <= 0)
                        {
                            state = State.Falling;

                            time = fallingTime;
                            var direction = Vector3.Normalize(lastCharacter.GetGravity());
                            cachedRigidbody.MovePosition(cachedRigidbody.position + direction * (fallSpeed * Time.deltaTime));
                        }
                    }
                    break;
                case State.Falling:
                    time -= Time.deltaTime;
                    if (time < 0)
                    {
                        if (respawnTime > 0)
                        {
                            time = respawnTime;
                            state = State.Respawning;
                            gameObject.SetActive(false);
                        }
                        else
                        {
                            Destroy(gameObject);
                        }
                    }
                    break;
                case State.Respawning:
                    time -= Time.deltaTime;
                    if (time < 0)
                    {
                        state = State.Normal;
                        transform.position = cachedPosition;
                        gameObject.SetActive(true);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}