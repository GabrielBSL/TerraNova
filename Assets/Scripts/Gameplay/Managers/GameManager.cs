using TNova.Events;
using UnityEngine;

namespace TNova.Gameplay.Managers
{
    public class GameManager : MonoBehaviour
    {
        private void OnEnable()
        {
            GameEvents.OnPauseRequested += ReceivePauseRequest;
        }
        private void OnDisable()
        {
            GameEvents.OnPauseRequested -= ReceivePauseRequest;
        }

        public void ReceivePauseRequest()
        {
            Time.timeScale = 0;
        }
    }
}
