using System;
using Animancer;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Example.Test
{
    public class Test : MonoBehaviour {
        public AnimancerComponent AnimancerComponent;
        public ClipTransition ClipTransition;
        
        [SerializeField]
        private PlayerInput playerInput;

        private void Start()
        {
            AnimancerEvent..parameter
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