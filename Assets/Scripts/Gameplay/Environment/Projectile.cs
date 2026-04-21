using System;
using System.Collections;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [Header("Properties")]
        [SerializeField] private ProjectileProperty property;

        [Header("Graphics")]
        [SerializeField] private LineRenderer projectileTrail;
        [SerializeField] [Range(1, 10)] private int trailNodes = 3;
        [SerializeField] private GameObject projectileSprite;

        public float Damage { get; set; } = 1;
        public float MaxLifetime { get; set; } = 99;
        public LayerMask ValidLayerMasks { get; set; }

        private int _initalizedTrailNodes;
        private Rigidbody2D _rb2d;

        private bool _targetHit;
        private Coroutine _lifetimeCoroutine;

        private void Awake()
        {
            TryGetComponent(out _rb2d);

            //Create line renderer nodes, also use _initilizedTrailNodes to avoid out of range exception in case 'trailNodes' is changed after initialization
            _initalizedTrailNodes = trailNodes + 1;
            projectileTrail.positionCount = _initalizedTrailNodes;
        }

        private void OnEnable()
        {
            _targetHit = false;
            projectileSprite.SetActive(true);

            //Set all nodes to initial position
            for (int i = 0; i < _initalizedTrailNodes; i++)
            {
                projectileTrail.SetPosition(i, transform.position);
            }

            _lifetimeCoroutine = StartCoroutine(DeactivateProjectileOnTime());
        }

        private void Start()
        {
            
        }

        private void Update()
        {
            SetTrailPosition();
        }

        private IEnumerator DeactivateProjectileOnTime()
        {
            yield return new WaitForSeconds(MaxLifetime);
            gameObject.SetActive(false);
        }

        private void SetTrailPosition()
        {
            //All nodes get the position of the following node
            for(int i = _initalizedTrailNodes - 1; i > 0; i--)
            {
                projectileTrail.SetPosition(i, projectileTrail.GetPosition(i - 1));
            }

            projectileTrail.SetPosition(0, transform.position);
        }

        public void SetVelocity(float newVelocity)
        {
            _rb2d.linearVelocity = transform.up * newVelocity;
        }

        public void SetTargetLayerMasks(LayerMask newTargetLayerMasks)
        {
            ValidLayerMasks = newTargetLayerMasks;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            //Check if projectile already hits something or if the collision has a valid layermaks
            if (_targetHit || ((ValidLayerMasks.value & (1 << collision.gameObject.layer)) == 0))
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
            projectileSprite.SetActive(false);

            //Wait for all the trail points to catch up
            for (int i = 0; i < _initalizedTrailNodes; i++)
            {
                yield return null;
            }

            gameObject.SetActive(false);
        }
    }
}
