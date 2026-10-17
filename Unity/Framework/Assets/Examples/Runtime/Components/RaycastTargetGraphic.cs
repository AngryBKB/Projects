using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class RaycastTargetGraphic : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }
    }
}
