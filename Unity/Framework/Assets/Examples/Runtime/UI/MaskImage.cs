using UnityEngine.UI;

namespace Examples
{
    public class MaskImage : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }
    }
}