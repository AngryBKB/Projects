using UnityEngine;

namespace Platformer.Example.Moba
{
    public class UIManager : MonoBehaviour
    {
        private static UIManager instance;
        
        private OverheadCamera overheadCamera;

        private void Awake()
        {
            instance = this;
        }

        public void MoveCamera(Direction4 direction)
        {
            overheadCamera.Move(direction);
        }
        
        public void SetCamera(OverheadCamera inCamera)
        {
            overheadCamera = inCamera;
        }

        public static UIManager Get()
        {
            return instance;
        }
    }
}