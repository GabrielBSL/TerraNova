using System;
using UnityEngine;

namespace TNova.Events
{
    public class GameEvents : MonoBehaviour
    {
        //Player related events
        public static event Action<float> OnPlayerMaxHealthChanged;
        public static event Action<float> OnPlayerHealthChanged;
        public static event Action<float> OnPlayerMaxGasChanged;
        public static event Action<float> OnPlayerGasChanged;
        public static event Action OnPlayerDeath;

        //Weapon related events
        public static event Action<Sprite, Sprite, int, int> OnWeaponActivated;
        public static event Action<int> OnWeaponMagazineChanged;
        public static event Action<float> OnWeaponReloadPercentage;

        //Player related invokes
        public static void RaisePlayerMaxHealthChanged(float maxHealth) => OnPlayerMaxHealthChanged?.Invoke(maxHealth);
        public static void RaisePlayerHealthChanged(float currentHealth) => OnPlayerHealthChanged?.Invoke(currentHealth);
        public static void RaisePlayerMaxGasChanged(float maxGas) => OnPlayerMaxGasChanged?.Invoke(maxGas);
        public static void RaisePlayerGasChanged(float currentGas) => OnPlayerGasChanged?.Invoke(currentGas);
        public static void RaiseOnPlayerDeath() => OnPlayerDeath?.Invoke();

        //Weapon related invokes
        public static void RaiseWeaponActivated(Sprite weaponSprite, Sprite weaponCrosshair, int maxMagazine, int currentMagazine) => 
            OnWeaponActivated?.Invoke(weaponSprite, weaponCrosshair, maxMagazine, currentMagazine);
        public static void RaiseWeaponMagazineChanged(int currentMagazine) => OnWeaponMagazineChanged?.Invoke(currentMagazine);
        public static void RaiseWeaponReloadPercentage(float reloadPercentage) => OnWeaponReloadPercentage?.Invoke(reloadPercentage);
    }
}