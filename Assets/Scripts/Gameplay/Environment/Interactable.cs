using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Interactable : MonoBehaviour
    {
        [Header("Outline")]
        [SerializeField] protected SpriteRenderer interactableRenderer;
        [SerializeField] [Range(0, 5)] private float outlineThickness;
        [SerializeField] private Color outlineColor;

        private Material _material;

        protected virtual void Awake()
        {
            _material = interactableRenderer.material;
            _material.SetFloat("Offset", 0);
        }

        public virtual void Highlight(bool activate)
        {
            _material.SetFloat("Offset", activate ? outlineThickness : 0);
        }

        public virtual void Interact(PlayerInteractionHandler player)
        {

        }
    }
}
