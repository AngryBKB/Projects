using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    /// <summary>
    /// 把 Graphic 的矩形网格重建成按极坐标半径生成的多边形（半径全为 1 时近似圆）。
    /// 与 XRadialPolygonImage 的区别是它不自己绘制，而是改写现有 Graphic 的网格，
    /// 因此可以继续使用 Image / RawImage 的 sprite、材质和原有组件配置。
    /// 需要挂在带有 Graphic 的 GameObject 上，适用于网格本身是矩形的图形。
    /// </summary>
    [DisallowMultipleComponent]
    public class XRadialPolygonMeshEffect : BaseMeshEffect
    {
        [SerializeField, Range(3, 128)]
        private int segments = 32;

        [SerializeField, Range(0, 360)]
        private float rotation;

        [Tooltip("为空或少于 3 项时按 segments 生成正多边形；否则按数组长度和每个顶点的半径生成。")]
        [SerializeField]
        private float[] distances;

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || graphic == null || vh.currentVertCount == 0)
            {
                return;
            }

            var rect = graphic.GetPixelAdjustedRect();
            var half = Mathf.Min(rect.width, rect.height) * 0.5f;
            if (half <= 0f)
            {
                return;
            }

            var vertex = new UIVertex();
            vh.PopulateUIVertex(ref vertex, 0);
            var color = vertex.color;

            var minU = float.MaxValue;
            var minV = float.MaxValue;
            var maxU = float.MinValue;
            var maxV = float.MinValue;

            var sourceVertCount = vh.currentVertCount;
            for (var i = 0; i < sourceVertCount; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                minU = Mathf.Min(minU, vertex.uv0.x);
                maxU = Mathf.Max(maxU, vertex.uv0.x);
                minV = Mathf.Min(minV, vertex.uv0.y);
                maxV = Mathf.Max(maxV, vertex.uv0.y);
            }

            var pointCount = distances != null && distances.Length >= 3 ? distances.Length : segments;
            var center = new Vector3(rect.center.x, rect.center.y, 0f);
            var centerUv = new Vector2((minU + maxU) * 0.5f, (minV + maxV) * 0.5f);

            vh.Clear();
            vh.AddVert(center, color, centerUv);

            var step = Mathf.PI * 2f / pointCount;
            var startAngle = rotation * Mathf.Deg2Rad;

            for (var i = 0; i < pointCount; i++)
            {
                var angle = startAngle + i * step;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                var radius = distances != null && distances.Length >= 3
                    ? Mathf.Clamp01(distances[i])
                    : 1f;

                var position = center + (Vector3)(direction * (half * radius));
                var normalized = direction * 0.5f + new Vector2(0.5f, 0.5f);
                var uv = new Vector2(
                    Mathf.Lerp(minU, maxU, normalized.x),
                    Mathf.Lerp(minV, maxV, normalized.y));

                vh.AddVert(position, color, uv);
            }

            for (var i = 0; i < pointCount - 1; i++)
            {
                vh.AddTriangle(i + 2, i + 1, 0);
            }

            vh.AddTriangle(1, pointCount, 0);
        }
    }
}
