using UnityEngine;
using UnityEngine.InputSystem;

namespace Platformer.Example.Moba
{
    public class MobaPlayerController : PlayerController
    {
        [SerializeField]
        private Character characterClass;

        [SerializeField]
        private LayerMask walkableLayer;

        private static readonly RaycastHit[] raycastHits = new RaycastHit[4];
        private Character character;
        private AIController aiController;
        private MobaUI mobaUI;
        
        protected override void Start()
        {
            base.Start();
            character = GameHelper.Instantiate(characterClass);
            aiController = character.GetController() as AIController;
            
            //((MobaUI)ui).SetCamera(cameraBase as OverheadCamera);
            mobaUI = GameMode.Get().GetUISystem().CreateUI<MobaUI>(this, nameof(MobaUI));
            mobaUI.SetCamera(cameraBase as OverheadCamera);
        }

        protected override void SetupInputComponent()
        {
            playerInput.BindAction("Character", "Zoom", InputEvent.Performed, ZoomAction);
        }
    
        protected override void Update()
        {
            base.Update();
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                if (cameraBase.ScreenPointToWorld(Mouse.current.position.ReadValue(), raycastHits, walkableLayer, out var point))
                {
                    aiController.MoveTo(point);
                }
            }
        }
        
        private void ZoomAction(InputAction.CallbackContext context)
        {
            cameraBase.OnZoom(context.ReadValue<float>());
        }

        protected override void OnDestroy()
        {
            playerInput.RemoveAction("Character", "Zoom", InputEvent.Performed, ZoomAction);

            base.OnDestroy();
        }
    }
}
