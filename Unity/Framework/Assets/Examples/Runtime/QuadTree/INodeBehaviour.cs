using UnityEngine;

namespace Examples
{
    public interface INodeBehaviour
    {
        Vector2 GetPosition();
        Bounds2D GetBounds();
        void SwapIn();
        void SwapOut();
    }
}