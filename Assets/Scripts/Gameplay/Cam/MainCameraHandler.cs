using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TNova.Gameplay.Cam
{
    public class MainCameraHandler : MonoBehaviour
    {
        public static MainCameraHandler Singleton { get; private set; }
        private CinemachineCamera _cineCam;
        [SerializeField] private Camera _mainCamera;

        private void Awake()
        {
            Singleton = this;
            TryGetComponent(out _cineCam);
        }

        public void Track(Transform objectToTrack)
        {
            _cineCam.Follow = objectToTrack;
        }

        public Vector2 GetMouseWorldPosition()
        {
            Vector2 mouseUIPosition = Mouse.current.position.ReadValue();
            return _mainCamera.ScreenToWorldPoint(mouseUIPosition);
        }
        public Vector2 GetMouseUIPosition()
        {
            return Mouse.current.position.ReadValue();
        }
    }
}
