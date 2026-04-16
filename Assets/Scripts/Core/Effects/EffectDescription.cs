using UnityEngine;

namespace TNova.Core.Effects
{
    public struct EffectDescription
    {
        public string name;
        public string description;
        public float duration; //if duration is less than 0, that it is considered permanent
        public Sprite icon;
    }
}
