using UnityEngine.UI;

namespace Examples
{
    public class EmptyImage : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }
    }
}