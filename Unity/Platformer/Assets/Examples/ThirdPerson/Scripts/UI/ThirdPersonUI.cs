using UnityEngine.InputSystem;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonUI : UI
    {
        public void Show()
        {
            if (gameObject.activeSelf)
            {
                return;
            }
            
            GameMode.Get().Pause();

            gameObject.SetActive(true);
            var playerController = (PlayerController)owner;
            var playerInput = playerController.GetPlayerInputComponent();
            playerInput.BindAction(InputActionMapName.Menu, InputActionName.Menu, InputEvent.Pressed, MenuOrBackAction);
            playerInput.BindAction(InputActionMapName.Menu, InputActionName.Back, InputEvent.Pressed, MenuOrBackAction);
            playerInput.EnableMap(InputActionMapName.Menu);

            GameMode.Get().GetUISystem().SetSelectedGameObject(transform.Find("Btn").gameObject);
        }

        public void Hide()
        {
            if (!gameObject.activeSelf)
            {
                return;
            }
            
            gameObject.SetActive(false);
            var playerController = (PlayerController)owner;
            var playerInput = playerController.GetPlayerInputComponent();
            
            playerInput.DisableMap(InputActionMapName.Menu);
            playerInput.RemoveAction(InputActionMapName.Menu, InputActionName.Menu, InputEvent.Pressed, MenuOrBackAction);
            playerInput.RemoveAction(InputActionMapName.Menu, InputActionName.Back, InputEvent.Pressed, MenuOrBackAction);
        }
        
        private void MenuOrBackAction(InputAction.CallbackContext context)
        {
            if (gameObject.activeSelf)
            {
                Continue();
            }
        }

        private void Continue()
        {
            Hide();
            GameMode.Get().UnPause();
        }

        public void OpenSettings()
        {
            var settings = GameMode.Get().GetUISystem().CreateUI<ThirdPersonSettings>(owner, nameof(ThirdPersonSettings));
            settings.onClosed.AddListener(() =>
            {
                gameObject.SetActive(true);
                GameMode.Get().GetUISystem().SetSelectedGameObject(transform.Find("SettingsBtn").gameObject);
            });

            gameObject.SetActive(false);
        }

        public void GotoMenu()
        {
            GameMode.Get().LoadSceneAsync(SceneHelper.menuScene);
        }
    }
}