using UnityEngine;

namespace TNova.Enemy
{
    [RequireComponent(typeof(EnemyController))]
    public class EnemyHealth : MonoBehaviour, IHealth
    {
        public void TakeDamage(float damage)
        {
            throw new System.NotImplementedException();
        }
    }
}
