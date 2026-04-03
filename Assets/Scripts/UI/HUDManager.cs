using TMPro;
using TNova.Events;
using UnityEngine;
using UnityEngine.InputSystem;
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
        [SerializeField] private Image crosshairHealthImage;
        [SerializeField] private Image crosshairGasImage;
        [SerializeField] private Image crosshairMagazineImage;

        private float _playerMaxHealth;
        private float _playerMaxGas;
        private float _playerMaxMagazine;
        private int _playerCurrentWeaponMagazineSize;

        //To make so that every crosshair bar have their own space, each one gets one portion of the circle
        private readonly float _crosshairHealthMaxFill = .5f;
        private readonly float _crosshairGasMaxFill = .25f;
        private readonly float _crosshairMagazineMaxFill = .25f;

        private void OnEnable()
        {
            GameEvents.OnPlayerMaxGasChanged += ReceivePlayerNewMaxGas;
            GameEvents.OnPlayerGasChanged += UpdateGasSlider;

            GameEvents.OnWeaponActivated += receiveNewWeaponInfo;
            GameEvents.OnWeaponMagazineChanged += ReceiveCurrentWeaponMagazine;
            GameEvents.OnWeaponReloadPercentage += ReceiveWeaponReloadPercentage;
        }
        private void OnDisable()
        {
            GameEvents.OnPlayerMaxGasChanged -= ReceivePlayerNewMaxGas;
            GameEvents.OnPlayerGasChanged -= UpdateGasSlider;

            GameEvents.OnWeaponActivated -= receiveNewWeaponInfo;
            GameEvents.OnWeaponMagazineChanged -= ReceiveCurrentWeaponMagazine;
            GameEvents.OnWeaponReloadPercentage -= ReceiveWeaponReloadPercentage;
        }

        private void Update()
        {
            SetCrosshairPosition();
        }

        private void SetCrosshairPosition()
        {
            crosshairImage.rectTransform.position = Mouse.current.position.ReadValue();
        }

        //Player events receiver functions
        private void ReceivePlayerNewMaxGas(float newMaxGas)
        {
            gasSlider.maxValue = newMaxGas;
            _playerMaxGas = newMaxGas;
        }
        private void UpdateGasSlider(float newCurrentGas)
        {
            gasSlider.value = newCurrentGas;
            //Converts it into int to get only the whole part of the float
            playerGasText.text = ((int)newCurrentGas).ToString();

            crosshairGasImage.fillAmount = (newCurrentGas / _playerMaxGas) * _crosshairGasMaxFill;
        }

        //Weapon events receiver functions
        private void receiveNewWeaponInfo(Sprite weaponCrosshair, int magazineSize)
        {
            crosshairImage.sprite = weaponCrosshair;
            _playerCurrentWeaponMagazineSize = magazineSize;
        }
        private void ReceiveCurrentWeaponMagazine(int currentMagazine)
        {
            float magazineSlideFill = ((float)currentMagazine / _playerCurrentWeaponMagazineSize) * _crosshairMagazineMaxFill;

            crosshairMagazineImage.fillAmount = magazineSlideFill;
            crosshairMagazineImage.color = Color.cyan;
        }
        private void ReceiveWeaponReloadPercentage(float currentPercentage)
        {
            crosshairMagazineImage.fillAmount = currentPercentage * _crosshairMagazineMaxFill;
            crosshairMagazineImage.color = Color.darkGray;
        }
    }
}