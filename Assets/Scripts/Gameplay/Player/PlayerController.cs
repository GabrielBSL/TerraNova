using TNova.Gameplay.Cam;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TNova.Gameplay.Player
{
    //||
    public class PlayerController : MonoBehaviour
    {
        [Header("Transforms")]
        [SerializeField] private Transform centerPoint;
        [SerializeField] private Transform cameraFocusPoint;

        public bool _isFacingRight = true;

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
        public void SetIsFacingRight(bool facingRight)
        {
            _isFacingRight = facingRight;
        }
        public bool GetIsFacingright()
        {
            return _isFacingRight;
        }
    }
}
