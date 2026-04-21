using TMPro;
using TNova.Core.Coroutines;
using TNova.Core.Effects;
using TNova.Events;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TNova.UI
{
    public class HUDManager : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button pauseButton;

        [Header("Player Info")]
        [SerializeField] private TextMeshProUGUI playerHealthText;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TextMeshProUGUI playerGasText;
        [SerializeField] private Slider gasSlider;
        [SerializeField] private Transform playerStatusLayoutGroup;
        [SerializeField] private HUDPlayerStatusInfo playerStatusInfoPrefab;

        [Header("Item Info")]
        [SerializeField] private Image weaponImage;
        [SerializeField] private Image consumableImage;
        [SerializeField] private Image abilityImage;
        [SerializeField] private Image abilityTimerImage;

        [Header("Crosshair")]
        [SerializeField] private Image crosshairImage;
        [SerializeField] private Image crosshairHealthImage;
        [SerializeField] private Image crosshairGasImage;
        [SerializeField] private Image crosshairMagazineImage;

        private float _playerMaxHealth;
        private float _playerMaxGas;
        private int _playerCurrentWeaponMagazineSize;

        //To make so that every crosshair bar have their own space, each one gets one portion of the circle
        private readonly float _crosshairHealthMaxFill = .5f;
        private readonly float _crosshairGasMaxFill = .25f;
        private readonly float _crosshairMagazineMaxFill = .25f;

        private void Awake()
        {
            pauseButton.onClick.AddListener(ReceivePauseGameButtonRequest);
        }

        private void OnEnable()
        {
            GameEvents.OnPlayerMaxGasChanged += ReceivePlayerNewMaxGas;
            GameEvents.OnPlayerGasChanged += ReceivePlayerCurrentGas;
            GameEvents.OnPlayerMaxHealthChanged += ReceivePlayerNewMaxHealth;
            GameEvents.OnPlayerHealthChanged += ReceivePlayerCurrentHealth;

            GameEvents.OnWeaponActivated += receiveNewWeaponInfo;
            GameEvents.OnWeaponMagazineChanged += ReceiveCurrentWeaponMagazine;
            GameEvents.OnWeaponReloadPercentage += ReceiveWeaponReloadPercentage;

            GameEvents.OnPlayerConsumableHighlight += ReceiveCurrentConsumable;
            GameEvents.OnAddPlayerStatusInfo += ReceiveAddPlayerStatusInfo;

            GameEvents.OnNewPlayerAbility += ReceiveNewAbilityIcon;
            GameEvents.OnPlayerAbilityUsed += ReceiveAbilityCooldown;
        }
        private void OnDisable()
        {
            GameEvents.OnPlayerMaxGasChanged -= ReceivePlayerNewMaxGas;
            GameEvents.OnPlayerGasChanged -= ReceivePlayerCurrentGas;
            GameEvents.OnPlayerMaxHealthChanged -= ReceivePlayerNewMaxHealth;
            GameEvents.OnPlayerHealthChanged -= ReceivePlayerCurrentHealth;

            GameEvents.OnWeaponActivated -= receiveNewWeaponInfo;
            GameEvents.OnWeaponMagazineChanged -= ReceiveCurrentWeaponMagazine;
            GameEvents.OnWeaponReloadPercentage -= ReceiveWeaponReloadPercentage;

            GameEvents.OnPlayerConsumableHighlight -= ReceiveCurrentConsumable;
            GameEvents.OnAddPlayerStatusInfo -= ReceiveAddPlayerStatusInfo;

            GameEvents.OnNewPlayerAbility -= ReceiveNewAbilityIcon;
            GameEvents.OnPlayerAbilityUsed -= ReceiveAbilityCooldown;
        }

        private void Update()
        {
            SetCrosshairPosition();
        }

        private void SetCrosshairPosition()
        {
            crosshairImage.rectTransform.position = Mouse.current.position.ReadValue();
        }

        private void ReceivePauseGameButtonRequest()
        {
            GameEvents.RaisePauseRequest();
        }

        //---------------------------------
        //Player events receiver functions
        //---------------------------------
        #region Player
        private void ReceivePlayerNewMaxHealth(float maxHealth)
        {
            healthSlider.maxValue = maxHealth;
            _playerMaxHealth = maxHealth;
        }
        private void ReceivePlayerCurrentHealth(float currentHealth)
        {
            healthSlider.value = currentHealth;
            //Converts it into int to get only the whole part of the float
            playerHealthText.text = ((int)currentHealth).ToString();
            crosshairHealthImage.fillAmount = (currentHealth / _playerMaxHealth) * _crosshairHealthMaxFill;
        }
        private void ReceivePlayerNewMaxGas(float newMaxGas)
        {
            gasSlider.maxValue = newMaxGas;
            _playerMaxGas = newMaxGas;
        }
        private void ReceivePlayerCurrentGas(float currentGas)
        {
            gasSlider.value = currentGas;
            //Converts it into int to get only the whole part of the float
            playerGasText.text = ((int)currentGas).ToString();
            crosshairGasImage.fillAmount = (currentGas / _playerMaxGas) * _crosshairGasMaxFill;
        }
        #endregion

        //---------------------------------
        //Weapon events receiver functions
        //---------------------------------
        #region Weapons
        private void receiveNewWeaponInfo(Sprite weaponSprite, Sprite weaponCrosshair, int magazineSize, int currentMagazine)
        {
            weaponImage.sprite = weaponSprite;
            crosshairImage.sprite = weaponCrosshair;
            _playerCurrentWeaponMagazineSize = magazineSize;
            ReceiveCurrentWeaponMagazine(currentMagazine);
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
        #endregion

        //---------------------------------
        //Consumable events receiver functions
        //---------------------------------
        #region Consumable
        private void ReceiveCurrentConsumable(Sprite consumableSprite)
        {
            //If consumable is null (player does not have a consumable equiped), it will only make it invisible
            consumableImage.color = new Color(1, 1, 1, consumableSprite == null ? 0 : 1);
            consumableImage.sprite = consumableSprite;
        }
        private void ReceiveAddPlayerStatusInfo(EffectDescription effectInfo)
        {
            var newPlayerStatus = Instantiate(playerStatusInfoPrefab, playerStatusLayoutGroup);
            newPlayerStatus.UpdateStatus(effectInfo);
        }
        #endregion

        //---------------------------------
        //Ability events receiver functions
        //---------------------------------
        #region Ability
        private void ReceiveNewAbilityIcon(Sprite abilityIcon)
        {
            abilityImage.color = new Color(1, 1, 1, abilityIcon == null ? 0 : 1);
            abilityImage.sprite = abilityIcon;
        }
        private void ReceiveAbilityCooldown(float cooldown)
        {
            CoroutineManager.TweenFloat(1, 0, cooldown, (float i) => { abilityTimerImage.fillAmount = i; } );
        }
        #endregion
    }
}