using UnityEngine;

namespace TNova.Environment
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        public float Damage {get; set;}

        private void OnCollisionEnter2D(Collision2D collision)
        {
            
        }
    }
}
