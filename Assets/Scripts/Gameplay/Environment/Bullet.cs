using System;
using System.Collections;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [Header("Graphics")]
        [SerializeField] private LineRenderer bulletTrail;
        [SerializeField] [Range(1, 10)] private int trailNodes = 3;
        [SerializeField] private GameObject bulletSprite;

        public float Damage { get; set; }
        public float MaxLifetime { get; set; } = 3;

        private int _initalizedTrailNodes;
        private Rigidbody2D _rb2d;

        private bool _targetHit;
        private Coroutine _lifetimeCoroutine;

        private void Awake()
        {
            TryGetComponent(out _rb2d);

            //Create line renderer nodes, also use _initilizedTrailNodes to avoid out of range exception in case 'trailNodes' is changed after initialization
            _initalizedTrailNodes = trailNodes + 1;
            bulletTrail.positionCount = _initalizedTrailNodes;
        }

        private void OnEnable()
        {
            _targetHit = false;
            bulletSprite.SetActive(true);

            //Set all nodes to initial position
            for (int i = 0; i < _initalizedTrailNodes; i++)
            {
                bulletTrail.SetPosition(i, transform.position);
            }

            _lifetimeCoroutine = StartCoroutine(DeactivateBulletOnTime());
        }

        private void Update()
        {
            SetTrailPosition();
        }

        private IEnumerator DeactivateBulletOnTime()
        {
            yield return new WaitForSeconds(MaxLifetime);
            gameObject.SetActive(false);
        }

        private void SetTrailPosition()
        {
            //All nodes get the position of the following node
            for(int i = _initalizedTrailNodes - 1; i > 0; i--)
            {
                bulletTrail.SetPosition(i, bulletTrail.GetPosition(i - 1));
            }

            bulletTrail.SetPosition(0, transform.position);
        }

        public void SetVelocity(float newVelocity)
        {
            _rb2d.linearVelocity = transform.up * newVelocity;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (_targetHit)
            {
                return;
            }

            _targetHit = true;
            if (collision.TryGetComponent(out ITarget validTarget))
            {
                validTarget.TakeHit(Damage);
            }

            StartCoroutine(DeactivationCoroutine());
        }

        private IEnumerator DeactivationCoroutine()
        {
            StopCoroutine(_lifetimeCoroutine);

            _rb2d.linearVelocity = Vector3.zero;
            bulletSprite.SetActive(false);

            //Wait for all the trail points to catch up
            for (int i = 0; i < _initalizedTrailNodes; i++)
            {
                yield return null;
            }

            gameObject.SetActive(false);
        }
    }
}
