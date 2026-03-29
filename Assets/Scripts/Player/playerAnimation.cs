using UnityEngine;

namespace TNova.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class playerAnimation : MonoBehaviour
    {
        [Header("Bones")]
        [SerializeField] private Transform lowerBodyBone;
        [SerializeField] private Transform upperBodyBone;

        [Header("Torso Movement")]
        [SerializeField] [Range(0, 180f)] private float maxTorsoAngle = 120f;

        [Header("Gizmos")]
        [SerializeField] private bool showMaxtorsoAngle;

        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        private void Update()
        {
            SetTorsoAngle();
        }

        /// <summary>
        /// Sets the rotation of both lower and upper bodies (torso) of the character based on the camera focus point position.
        /// It also rotates the player in case the angle is greater than the maxtorsoAngle
        /// </summary>
        private void SetTorsoAngle()
        {
            //Get the angle between the x axis and the vertice created by the player's center point and the camera focus point position
            Vector2 focusDirection = _controller.GetCameraFocusPointPosition() - _controller.GetCenter();
            float angle = Mathf.Atan2(focusDirection.y, focusDirection.x) * Mathf.Rad2Deg;
        }
    }
}
