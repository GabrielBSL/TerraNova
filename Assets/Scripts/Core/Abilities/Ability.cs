using UnityEngine;

namespace TNova.Core.Abilities
{
    public abstract class Ability : ScriptableObject
    {
        public abstract System.Type GetDataType();
        public abstract void Activate(GameObject target, AbilityData data, float duration);
    }
}