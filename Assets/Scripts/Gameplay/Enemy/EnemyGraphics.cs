using System.Collections;
using UnityEngine;

namespace TNova.Gameplay.Enemy
{
    [RequireComponent(typeof(EnemyHealth))]
    public class EnemyGraphics : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer enemyRenderer;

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
            _health.OnDamageTake += ReceivePlayerHealthPercentage;
        }
        private void OnDisable()
        {
            _health.OnDamageTake -= ReceivePlayerHealthPercentage;
        }

        private void ReceivePlayerHealthPercentage(float percentage)
        {
            if (_blinking)
            {
                StopAllCoroutines();
            }

            StartCoroutine(BlinkEffectCoroutine(percentage));
        }

        //Get the renderer blinking material and applies the blinking effect for a short period of time
        //Depending of the percentage of the health left, a different position on the gradient will be picked as the blinking color
        private IEnumerator BlinkEffectCoroutine(float percentage)
        {
            _blinking = true;
            float blinkTimer = blinkDecaySpeed;

            enemyRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat("BlinkColor", 1 - percentage);

            while (blinkTimer > 0)
            {
                yield return null;
                blinkTimer -= Time.deltaTime;

                enemyRenderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetFloat("BlinkFactor", Mathf.Max(blinkTimer / blinkDecaySpeed, 0));
            }
            _blinking = false;
        }
    }
}
