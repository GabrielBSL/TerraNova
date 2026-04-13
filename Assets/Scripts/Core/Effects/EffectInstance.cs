using UnityEngine;

namespace TNova.Core.Effects
{
    [System.Serializable]
    public class EffectInstance
    {
        public Effect effect;
        [SerializeReference] public EffectData data;
    }
}
