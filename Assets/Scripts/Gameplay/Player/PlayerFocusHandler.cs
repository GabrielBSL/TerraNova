using System;
using TNova.Gameplay.Cam;
using TNova.Core.Drawing;
using UnityEngine;

namespace TNova.Gameplay.Player
{
    public class PlayerFocusHandler : MonoBehaviour
    {
        [Header("Camera Focus")]
        [SerializeField] private Transform centerPoint;
        [SerializeField] private Transform cameraFocusPoint;
        [SerializeField][Range(0f, 1f)] private float distanceBiasX;
        [SerializeField][Range(0f, 1f)] private float distanceBiasY;
        [SerializeField] private Vector2 maxDistanceFromPlayer;

        [Header("Gizmos")]
        [SerializeField] private bool enableGizmos;
        [SerializeField] private bool showCameraFocusPointPosition;
        [SerializeField] private bool showCameraBorders;

        private void Awake()
        {
            MainCameraHandler.Singleton?.Track(cameraFocusPoint);
        }

        private void Update()
        {
            SetCameraFocusPointPosition();
        }

        /// <summary>
        /// Calculate the preferable position for the camera focus point depending on the mouse position
        /// </summary>
        private void SetCameraFocusPointPosition()
        {
            if (MainCameraHandler.Singleton == null)
            {
                Debug.LogWarning("The Main Camera Handler Singleton is null");
                return;
            }

            Vector2 mousePosition = MainCameraHandler.Singleton.GetMouseWorldPosition();

            //First it gets the distance from center to mouse, then multiply that distance by a bias and clamp the result between the limit bounds
            float mouseDistanceX = mousePosition.x - centerPoint.position.x;
            float finalXDistanceX = centerPoint.position.x + Mathf.Clamp(mouseDistanceX * distanceBiasX, -maxDistanceFromPlayer.x, maxDistanceFromPlayer.x);

            float mouseDistanceY = mousePosition.y - centerPoint.position.y;
            float finalXDistanceY = centerPoint.position.y + Mathf.Clamp(mouseDistanceY * distanceBiasY, -maxDistanceFromPlayer.y, maxDistanceFromPlayer.y); ;

            cameraFocusPoint.position = new Vector2(finalXDistanceX, finalXDistanceY);
        }
        
        public Vector2 GetCameraFocusPointPosition()
        {
            if (cameraFocusPoint == null)
            {
                Debug.LogWarning("player center focus point not set");
                return transform.position;
            }

            return cameraFocusPoint.position;
        }
        public Vector2 GetCenter()
        {
            if (centerPoint == null)
            {
                Debug.LogWarning("player center point not set");
                return transform.position;
            }

            return centerPoint.position;
        }

        private void OnDrawGizmos()
        {
            if (!enableGizmos)
            {
                return;
            }
            if(centerPoint == null || cameraFocusPoint == null)
            {
                return;
            }

            if (showCameraBorders)
            {
                //maxDistanceFromPlayer is multiplied because it describe the distance from center to left, center to right right, to top and to bottom
                Drawer2D.GizmoDrawBox(centerPoint.position, maxDistanceFromPlayer * 2, Color.red);
            }

            if (Application.isPlaying && showCameraFocusPointPosition)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(cameraFocusPoint.position, 1f);
            }
        }
    }
}