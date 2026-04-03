using System.Collections;
using UnityEngine;

namespace TNova.Gameplay.Enemy
{
    [RequireComponent(typeof(EnemyHealth))]
    public class EnemyGraphics : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer renderer;

        [Header("Hit Effect")]
        [SerializeField] private Gradient blinkingGradient;
        [SerializeField] private float blinkDecaySpeed = .4f;

        private bool _blinking;
        private EnemyHealth _health;
        private MaterialPropertyBlock _propertyBlock;

        private void Awake()
        {
            TryGetComponent(out _health);
            _propertyBlock = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            _health.OnHealthChange += ReceivePlayerHealthPercentage;
        }
        private void OnDisable()
        {
            _health.OnHealthChange -= ReceivePlayerHealthPercentage;
        }

        private void ReceivePlayerHealthPercentage(float percentage)
        {
            if (_blinking)
            {
                StopAllCoroutines();
            }

            StartCoroutine(BlinkEffectCoroutine(percentage));
        }

        private IEnumerator BlinkEffectCoroutine(float percentage)
        {
            _blinking = true;
            float blinkTimer = blinkDecaySpeed;

            renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat("BlinkColor", 1 - percentage);

            while (blinkTimer > 0)
            {
                yield return null;
                blinkTimer -= Time.deltaTime;

                renderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetFloat("BlinkFactor", Mathf.Max(blinkTimer / blinkDecaySpeed, 0));
            }
            _blinking = false;
        }
    }
}
