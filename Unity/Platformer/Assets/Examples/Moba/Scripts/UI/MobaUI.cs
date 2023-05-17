using UnityEngine;

namespace Platformer.Example.Moba
{
    public class MobaUI : UI
    {
        private OverheadCamera overheadCamera;

        public void MoveCamera(Direction6 direction, Space space = Space.World)
        {
            overheadCamera.Move(direction, space);
        }
        
        public void SetCamera(OverheadCamera inCamera)
        {
            overheadCamera = inCamera;
        }
    }
}