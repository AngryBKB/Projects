using UnityEngine;

namespace Platformer.Example.ThirdPerson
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