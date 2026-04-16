using UnityEngine;

namespace TNova.Core.Effects
{
    [System.Serializable]
    public class EffectInstance
    {
        [SerializeField] private Effect effect;
        [SerializeReference] private EffectData data;

        public Effect GetEffect() { return effect; }
        public EffectData GetData() { return data; }
    }
}
