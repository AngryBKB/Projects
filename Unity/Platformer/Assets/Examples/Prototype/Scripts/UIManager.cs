using UnityEngine;

namespace Platformer.Example.Prototype
{
    public class UIManager : MonoBehaviour
    {
        public void OnCapsule()
        {
            var playerController = GameMode.Get().GetFirstPlayerController();
            //playerController.Possess(null);
        }

        public void OnYBot()
        {
            
        }
    }
}