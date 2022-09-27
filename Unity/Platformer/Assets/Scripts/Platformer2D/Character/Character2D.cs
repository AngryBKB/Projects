using UnityEngine;

namespace Platformer2D
{
    public class Character2D : MonoBehaviour
    {
        private CharacterController2D controller;
    
        // Start is called before the first frame update
        void Start()
        {
            controller = GetComponent<CharacterController2D>();
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                const int h = 3;
                
                controller.AddVerticalForce(Mathf.Sqrt(2f * h * Mathf.Abs(controller.getParameters.gravity)));
            }
        }
    }
}

