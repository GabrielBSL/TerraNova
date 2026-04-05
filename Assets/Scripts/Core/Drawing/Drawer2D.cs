using System;
using System.Collections.Generic;
using System.Linq;
using TNova.Core.Coroutines;
using UnityEngine;

namespace TNova.Core.Drawing
{
    /// <summary>
    /// Gizmo draw helper, draw complex shapes with just a couple entries
    /// </summary>
    public static class Drawer2D
    {
        //Variables for runtime renderers (avoid having to create and destroy objects everytime)
        private static List<LineRenderer> _lineRenderes = new List<LineRenderer>();

        //----------------------------
        // Runtime renders
        //----------------------------

        //Renders an line using the lineRenderer component
        public static void RendererDrawLine(Vector2 startPoint, Vector2 endPoint, float width, float duration, Material hitscanMaterial)
        {
            LineRenderer lineRendererComponent = _lineRenderes.FirstOrDefault(line => !line.gameObject.activeSelf);

            if(lineRendererComponent == null)
            {
                GameObject lineRendererGameObj = new GameObject();
                lineRendererComponent = lineRendererGameObj.AddComponent<LineRenderer>();
                _lineRenderes.Add(lineRendererComponent);
            }
            else
            {
                lineRendererComponent.gameObject.SetActive(true);
            }

            lineRendererComponent.material = hitscanMaterial;
            lineRendererComponent.positionCount = 2;
            lineRendererComponent.SetPosition(0, startPoint);
            lineRendererComponent.SetPosition(1, endPoint);

            //Define actions for what the tween iteration will do each frame
            Action<float> lineWidthUpdate = value =>
            {
                lineRendererComponent.startWidth = value;
                lineRendererComponent.endWidth = value;
            };
            Action lineEnd = () =>
            {
                lineRendererComponent.gameObject.SetActive(false);
            };

            CoroutineManager.TweenFloatPingPong(0, width, duration, lineWidthUpdate, lineEnd);
        }

        //----------------------------
        // Gizmo Renders
        //----------------------------

        public static void GizmoDrawBox(Vector2 origin, Vector2 size, Color boxColor)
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