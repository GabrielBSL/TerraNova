using TNova.Core.Coroutines;
using TNova.Core.Effects;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TNova.UI
{
    public class HUDPlayerStatusInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image statusRenderer;
        [SerializeField] private Image timerImage;

        private Coroutine _timerImageCoroutine;

        private void OnDisable()
        {
            CoroutineManager.StopSceneCoroutine(_timerImageCoroutine);
        }

        public void UpdateStatus(EffectDescription statusInfo)
        {
            statusRenderer.sprite = statusInfo.icon;

            if(statusInfo.duration >= 0) 
            {
                _timerImageCoroutine = CoroutineManager.TweenFloat(0, 1, statusInfo.duration, UpdateTimerImage, () => { Destroy(gameObject); });
            }
        }

        private void UpdateTimerImage(float fill)
        {
            timerImage.fillAmount = fill;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {

        }

        public void OnPointerExit(PointerEventData eventData)
        {

        }
    }
}