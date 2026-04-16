using TNova.Core.Effects;
using UnityEngine;

namespace TNova.Gameplay.Effects.Data
{
    [System.Serializable]
    public class ModifyGasConsumptionData : EffectData
    {
        [Header("Modifiers")]
        [SerializeField] private float amount;
        [SerializeField] [Tooltip("To make it permanent, give it a negative value")] private float duration;

        public float GetAmount() { return amount; }
        public float GetDuration() { return duration; }
    }
}