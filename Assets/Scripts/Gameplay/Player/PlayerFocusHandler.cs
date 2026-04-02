using System;
using TNova.Gameplay.Cam;
using TNova.Gameplay.Utils.Graphics;
using UnityEngine;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerFocusHandler : MonoBehaviour
    {
        [Header("Camera Focus")]
        [SerializeField][Range(0f, 1f)] private float distanceBiasX;
        [SerializeField][Range(0f, 1f)] private float distanceBiasY;
        [SerializeField] private Vector2 maxDistanceFromPlayer;

        [Header("Gizmos")]
        [SerializeField] private bool enableGizmos;
        [SerializeField] private bool showCameraFocusPointPosition;
        [SerializeField] private bool showCameraBorders;

        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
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
            float mouseDistanceX = mousePosition.x - _controller.GetCenter().x;
            float finalXDistanceX = _controller.GetCenter().x + Mathf.Clamp(mouseDistanceX * distanceBiasX, -maxDistanceFromPlayer.x, maxDistanceFromPlayer.x);

            float mouseDistanceY = mousePosition.y - _controller.GetCenter().y;
            float finalXDistanceY = _controller.GetCenter().y + Mathf.Clamp(mouseDistanceY * distanceBiasY, -maxDistanceFromPlayer.y, maxDistanceFromPlayer.y); ;

            _controller.SetCameraFocusPointPosition(new Vector2(finalXDistanceX, finalXDistanceY));
        }

        private void OnDrawGizmos()
        {
            if (!enableGizmos)
            {
                return;
            }

            TryGetComponent(out PlayerController controllerGizmo);

            if (showCameraBorders)
            {
                //maxDistanceFromPlayer is multiplied because it describe the distance from center to left, center to right right, to top and to bottom
                Drawer2D.DrawBox(controllerGizmo.GetCenter(), maxDistanceFromPlayer * 2, Color.red);
            }

            if (Application.isPlaying && showCameraFocusPointPosition)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(controllerGizmo.GetCameraFocusPointPosition(), 1f);
            }
        }
    }
}