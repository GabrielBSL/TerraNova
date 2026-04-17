using TNova.Core.Attributes;
using UnityEngine;

namespace TNova.Core.Abilities
{
    [System.Serializable]
    public abstract class AbilityData
    {
        [Header("Description")]
        [SerializeField] private bool notifyHud;
        [SerializeField] [ShowIf(nameof(notifyHud), true)] private string name;
        [SerializeField] [ShowIf(nameof(notifyHud), true)][TextArea(3, 10)] private string description;
        [SerializeField] [ShowIf(nameof(notifyHud), true)] private Sprite icon;

        public string GetName() { return name; }
        public string GetDescription() { return description; }
        public Sprite GetIcon() { return icon; }
        public bool GetNotifyHud() { return notifyHud; }
    }
}
