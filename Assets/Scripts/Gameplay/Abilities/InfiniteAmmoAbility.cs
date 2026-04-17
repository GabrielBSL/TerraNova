using TNova.Core.Abilities;
using TNova.Core.Coroutines;
using TNova.Core.Effects;
using TNova.Events;
using TNova.Gameplay.Abilities.Data;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Abilities
{
    [CreateAssetMenu(menuName = "TerraNova/Ability/Infinity Ammo")]
    public class InfiniteAmmoAbility : Ability
    {
        public override System.Type GetDataType() => typeof(InfiniteAmmoData);

        public override void Activate(GameObject target, AbilityData data, float abilityDuration)
        {
            var infiniteAmmoData = (InfiniteAmmoData)data;

            if (target.TryGetComponent(out PlayerWeaponHandler playerWeaponHandler))
            {
                if (infiniteAmmoData.GetNotifyHud())
                {
                    EffectDescription effectInfo = new EffectDescription()
                    {
                        name = infiniteAmmoData.GetName(),
                        description = infiniteAmmoData.GetDescription(),
                        icon = infiniteAmmoData.GetIcon(),
                        duration = abilityDuration,
                    };

                    GameEvents.RaiseAddPlayerStatusInfo(effectInfo);
                }

                playerWeaponHandler.SetAmmoConsumption(false);
                CoroutineManager.InvokeOnEnd(abilityDuration, () => { playerWeaponHandler.SetAmmoConsumption(true); });
            }
        }
    }
}
