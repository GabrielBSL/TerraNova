using UnityEngine;

namespace TNova.Gameplay.Utils.Math
{
    public static class RotateVector
    {
        public static Vector2 Rotate2D(Vector2 v, float degrees)
        {
            //Convert degrees to radians because Mathf.Sin/Cos work in radians
            float rad = degrees * Mathf.Deg2Rad;

            //Get cosine and sine of the rotation angle
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);

            //2D rotation matrix:
            return new Vector2(
                v.x * cos - v.y * sin,
                v.x * sin + v.y * cos
            );
        }
    }
}