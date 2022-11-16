using UnityEngine.UI;

namespace Examples
{
    public class EmptyImage : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }
    }
}