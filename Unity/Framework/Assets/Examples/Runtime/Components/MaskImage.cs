using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class MaskImage : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }
    }
}