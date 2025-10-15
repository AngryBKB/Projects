// using UnityEngine.InputSystem;
//
// namespace Platformer.Example.ThirdPerson
// {
//     public class ThirdPersonMenu : UI
//     {
//         public void Show()
//         {
//             if (gameObject.activeSelf)
//             {
//                 return;
//             }
//             
//             gameObject.SetActive(true);
//             var playerController = (PlayerController)owner;
//             var playerInput = playerController.GetPlayerInputComponent();
//             playerInput.BindAction("Menu", "Menu", InputEvent.Pressed, MenuAction);
//             playerInput.EnableMap("Menu");
//
//             GameMode.Get().GetUISystem().SetSelectedGameObject(transform.Find("Btn").gameObject);
//         }
//
//         public void Hide()
//         {
//             if (!gameObject.activeSelf)
//             {
//                 return;
//             }
//             
//             gameObject.SetActive(false);
//             var playerController = (PlayerController)owner;
//             var playerInput = playerController.GetPlayerInputComponent();
//             
//             playerInput.DisableMap("Menu");
//             playerInput.RemoveAction("Menu", "Menu", InputEvent.Pressed, MenuAction);
//         }
//         
//         private void MenuAction(InputAction.CallbackContext context)
//         {
//             Hide();
//             GameMode.Get().UnPause();
//         }
//
//         public void Menu()
//         {
//             GameMode.Get().LoadSceneAsync(SceneHelper.menuScene);
//         }
//     }
// }