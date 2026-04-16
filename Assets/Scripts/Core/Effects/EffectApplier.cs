using System.Collections.Generic;
using UnityEngine;

namespace TNova.Core.Effects
{
    [System.Serializable]
    public class EffectApplier
    {
        [SerializeField] private List<EffectInstance> effects;

        public void Apply(GameObject target)
        {
            foreach (var effectInstance in effects)
            {
                effectInstance.GetEffect().Apply(target, effectInstance.GetData());
            }
        }
    }
}
