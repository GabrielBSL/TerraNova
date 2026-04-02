using System.Collections.Generic;

namespace TNova.Gameplay.Utils.Pool.Internals
{
    public static class PoolKeyToString
    {
        public static Dictionary<PoolKey, string> _translatedKeys = new Dictionary<PoolKey, string>();

        public static string Translate(PoolKey key)
        {
            if (!_translatedKeys.ContainsKey(key))
            {
                _translatedKeys[key] = key.ToString();
            }

            return _translatedKeys[key];
        }
    }
}
