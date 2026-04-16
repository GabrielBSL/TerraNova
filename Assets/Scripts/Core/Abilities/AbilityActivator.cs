using System.Collections.Generic;
using UnityEngine;

namespace TNova.Core.Abilities
{
    [System.Serializable]
    public class AbilityActivator 
    {
        [SerializeField] private List<AbilityInstance> abilities;

        public void Activate(GameObject target, float duration)
        {
            foreach (var abilityInstance in abilities)
            {
                abilityInstance.GetAbility().Activate(target, abilityInstance.GetData(), duration);
            }
        }
    }
}
