using UnityEngine;

namespace TNova.Core.Effects
{
    public abstract class Effect : ScriptableObject
    {
        public abstract System.Type GetDataType();
        public abstract void Apply(GameObject target, EffectData data);
    }
}
