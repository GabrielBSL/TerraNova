using TNova.Cam;
using UnityEngine;

namespace TNova.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Transform centerPoint;
        [SerializeField] private Transform cameraFocusPoint;

        public bool IsFacingRight { get; private set; } = true;

        private void Start()
        {
            //Sets the camera to track the cameraFocusPoint transform
            MainCameraHandler.Singleton?.Track(cameraFocusPoint);
        }

        public Vector2 GetCenter()
        {
            if(centerPoint == null)
            {
                Debug.LogWarning("player center point not set");
                return transform.position;
            }

            return centerPoint.position;
        }

        public void SetCameraFocusPointPosition(Vector2 newPosition)
        {
            cameraFocusPoint.position = newPosition;
        }
        public Vector2 GetCameraFocusPointPosition()
        {
            return cameraFocusPoint.position;
        }
    }
}
