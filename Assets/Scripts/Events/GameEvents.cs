using System;
using UnityEngine;

namespace TNova.Events
{
    public class GameEvents : MonoBehaviour
    {
        //Player related events
        public static event Action<float> PlayerMaxHealthChanged;
        public static event Action<float> PlayerCurrentHealthChanged;
        public static event Action<float> PlayerMaxGasChanged;
        public static event Action<float> PlayerCurrentGasChanged;

        public static void RaisePlayerMaxHealthChanged(float newMaxHealth) => PlayerMaxHealthChanged?.Invoke(newMaxHealth);
        public static void RaisePlayerCurrentHealthChanged(float newCurrentHealth) => PlayerCurrentHealthChanged?.Invoke(newCurrentHealth);
        public static void RaisePlayerMaxGasChanged(float newMaxGas) => PlayerMaxGasChanged?.Invoke(newMaxGas);
        public static void RaisePlayerCurrentGasChanged(float newCurrentGas) => PlayerCurrentGasChanged?.Invoke(newCurrentGas);
        
    }
}