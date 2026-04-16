using UnityEngine;

namespace TNova.Core.Abilities
{
    [System.Serializable]
    public class AbilityInstance
    {
        [SerializeField] private Ability ability;
        [SerializeReference] private AbilityData data;

        public Ability GetAbility() { return ability; }
        public AbilityData GetData() { return data; }
    }
}
