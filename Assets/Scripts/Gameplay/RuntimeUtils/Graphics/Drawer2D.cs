using UnityEngine;

namespace TNova.Gameplay.Utils.Graphics
{
    /// <summary>
    /// Gizmo draw helper, draw complex shapes with just a couple entries
    /// </summary>
    public static class Drawer2D
    {
        public static void DrawBox(Vector2 origin, Vector2 size, Color boxColor)
        {
            var halfSize = size / 2;

            Gizmos.color = boxColor;

            //Calculate the box vertices positions
            Vector2 upLeft = origin + new Vector2(-halfSize.x, halfSize.y);
            Vector2 upRight = origin + new Vector2(halfSize.x, halfSize.y);
            Vector2 downRight = origin + new Vector2(halfSize.x, -halfSize.y);
            Vector2 downLeft = origin + new Vector2(-halfSize.x, -halfSize.y);

            Gizmos.DrawLine(upLeft, upRight);
            Gizmos.DrawLine(upRight, downRight);
            Gizmos.DrawLine(downRight, downLeft);
            Gizmos.DrawLine(downLeft, upLeft);
        }
    }
}