using Platformer;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Examples.Grab
{
    public class GrabablePlatform : Volume
    {
        private Rigidbody rigidbodyCache;
        private CharacterMovement movement;

        protected override void Start()
        {
            rigidbodyCache = GetComponent<Rigidbody>();
        }

        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            if (other.TryGetComponent(out movement))
            {
                movement.SetUseGravity(false);
                movement.StopMovement();
                movement.SetPlatform(rigidbodyCache);
            }
        }

        private void Update()
        {
            if (Keyboard.current.qKey.wasPressedThisFrame && movement != null)
            {
                movement.SetUseGravity(true);
                movement.SetPlatform(null);
                movement = null;
            }
        }
    }
}