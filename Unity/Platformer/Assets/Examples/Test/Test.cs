using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Example.Test
{
    public class Test : MonoBehaviour
    {
        [SerializeField]
        private PlayerInput playerInput;

        private void Start()
        {

            playerInput.onControlsChanged += input =>
            {
            };
        }

        private void Update()
        {
            Debug.LogError(playerInput.currentControlScheme);
        }
    }
}