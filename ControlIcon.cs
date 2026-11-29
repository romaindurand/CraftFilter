using UnityEngine;
using UnityEngine.UI;

namespace CraftFilter
{
    internal enum IconShape
    {
        Close,
        ChevronDown,
        ChevronRight,
        ChevronLeft
    }

    internal sealed class ControlIcon : MaskableGraphic
    {
        private const float HalfStroke = 0.85f;
        private IconShape shape;

        public void SetShape(IconShape value)
        {
            shape = value;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Vector2 center = GetPixelAdjustedRect().center;
            if (shape == IconShape.Close)
            {
                AddStroke(mesh, center + new Vector2(-3.5f, -3.5f), center + new Vector2(3.5f, 3.5f));
                AddStroke(mesh, center + new Vector2(-3.5f, 3.5f), center + new Vector2(3.5f, -3.5f));
                return;
            }

            Vector2 direction = shape == IconShape.ChevronDown ? Vector2.down
                : shape == IconShape.ChevronRight ? Vector2.right : Vector2.left;
            Vector2 tip = center + direction * 2.25f;
            Vector2 baseCenter = center - direction * 2.25f;
            Vector2 wing = Vector2.Perpendicular(direction) * 4.5f;
            // The two 45-degree strokes share a miter at the tip.
            Vector2 join = -direction * (HalfStroke * Mathf.Sqrt(2f));
            AddStroke(mesh, baseCenter - wing, tip, endJoin: join);
            AddStroke(mesh, tip, baseCenter + wing, startJoin: join);
        }

        private void AddStroke(VertexHelper mesh, Vector2 start, Vector2 end, Vector2? startJoin = null, Vector2? endJoin = null)
        {
            Vector2 edge = Vector2.Perpendicular(end - start).normalized * HalfStroke;
            Vector2 startEdge = startJoin ?? edge;
            Vector2 endEdge = endJoin ?? edge;
            int index = mesh.currentVertCount;
            mesh.AddVert(start + startEdge, color, Vector2.zero);
            mesh.AddVert(end + endEdge, color, Vector2.zero);
            mesh.AddVert(end - endEdge, color, Vector2.zero);
            mesh.AddVert(start - startEdge, color, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index, index + 2, index + 3);
        }
    }
}
