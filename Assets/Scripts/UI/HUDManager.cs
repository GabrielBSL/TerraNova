using System;
using TMPro;
using TNova.Events;
using UnityEngine;
using UnityEngine.UI;

namespace TNova.UI
{
    public class HUDManager : MonoBehaviour
    {
        [Header("PlayerInfo")]
        [SerializeField] private TextMeshProUGUI playerHealthText;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TextMeshProUGUI playerGasText;
        [SerializeField] private Slider gasSlider;

        [Header("Crosshair")]
        [SerializeField] private Image crosshairImage;

        private void OnEnable()
        {
            GameEvents.PlayerMaxGasChanged += ReceivePlayerNewMaxGas;
            GameEvents.PlayerCurrentGasChanged += UpdateGasSlider;
        }
        private void OnDisable()
        {
            GameEvents.PlayerMaxGasChanged -= ReceivePlayerNewMaxGas;
            GameEvents.PlayerCurrentGasChanged -= UpdateGasSlider;
        }

        private void ReceivePlayerNewMaxGas(float newMaxGas)
        {
            gasSlider.maxValue = newMaxGas;
        }
        private void UpdateGasSlider(float newCurrentGas)
        {
            gasSlider.value = newCurrentGas;
            //Converts it into int to get only the whole part of the float
            playerGasText.text = ((int)newCurrentGas).ToString();
        }
    }
}