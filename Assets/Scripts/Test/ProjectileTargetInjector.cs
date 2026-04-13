using TNova.Gameplay.Environment;
using UnityEngine;

namespace TNova.Test
{
    public class ProjectileTargetInjector : MonoBehaviour                                
    {
        [SerializeField] private LayerMask layerMaskToInject;

        private void Start()
        {
            TryGetComponent(out Projectile projectile);
            projectile.SetTargetLayerMasks(layerMaskToInject);
        }
    }
}