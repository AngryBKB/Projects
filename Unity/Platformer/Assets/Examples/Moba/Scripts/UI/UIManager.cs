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

        public void MoveCamera(Direction6 direction, Space space = Space.World)
        {
            overheadCamera.Move(direction, space);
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