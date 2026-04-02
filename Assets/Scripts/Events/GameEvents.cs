using System;
using UnityEngine;

namespace TNova.Events
{
    public class GameEvents : MonoBehaviour
    {
        //Player related events
        public static event Action<float> PlayerMaxHealthChanged;
        public static event Action<float> PlayerHealthChanged;
        public static event Action<float> PlayerMaxGasChanged;
        public static event Action<float> PlayerGasChanged;

        //Weapon related events
        public static event Action<Sprite, int> WeaponActivated;
        public static event Action<int> WeaponMagazineChanged;
        public static event Action<float> WeaponReloadPercentage;

        //Player related invokes
        public static void RaisePlayerMaxHealthChanged(float maxHealth) => PlayerMaxHealthChanged?.Invoke(maxHealth);
        public static void RaisePlayerHealthChanged(float currentHealth) => PlayerHealthChanged?.Invoke(currentHealth);
        public static void RaisePlayerMaxGasChanged(float maxGas) => PlayerMaxGasChanged?.Invoke(maxGas);
        public static void RaisePlayerGasChanged(float currentGas) => PlayerGasChanged?.Invoke(currentGas);

        //Weapon related invokes
        public static void RaiseWeaponActivated(Sprite weaponCrosshair, int maxMagazine) => WeaponActivated?.Invoke(weaponCrosshair, maxMagazine);
        public static void RaiseWeaponMagazineChanged(int currentMagazine) => WeaponMagazineChanged?.Invoke(currentMagazine);
        public static void RaiseWeaponReloadPercentage(float reloadPercentage) => WeaponReloadPercentage?.Invoke(reloadPercentage);
    }
}