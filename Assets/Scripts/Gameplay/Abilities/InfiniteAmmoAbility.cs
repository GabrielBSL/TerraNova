using TNova.Core.Abilities;
using TNova.Core.Coroutines;
using TNova.Gameplay.Abilities.Data;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Abilities
{
    [CreateAssetMenu(menuName = "TerraNova/Ability/Infinity Ammo")]
    public class InfiniteAmmoAbility : Ability
    {
        public override System.Type GetDataType() => typeof(InfiniteAmmoData);

        public override void Activate(GameObject target, AbilityData data, float duration)
        {
            var infiniteAmmoData = (InfiniteAmmoData)data;

            if (target.TryGetComponent(out PlayerWeaponHandler playerWeaponHandler))
            {
                playerWeaponHandler.SetAmmoConsumption(true);
                CoroutineManager.InvokeOnEnd(duration, () => { playerWeaponHandler.SetAmmoConsumption(false); });
            }
        }
    }
}
