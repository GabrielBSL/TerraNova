using System;
using TNova.Core.Coroutines;
using TNova.Core.Effects;
using TNova.Events;
using TNova.Gameplay.Effects.Data;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Effects
{
    [CreateAssetMenu(menuName = "TerraNova/Effects/Modify Gas Tank")]
    public class ModifyGasConsumptionEffect : Effect
    {
        public override Type GetDataType() => typeof(ModifyGasConsumptionData);

        public override void Apply(GameObject target, EffectData data)
        {
            var gasConsumptionData = (ModifyGasConsumptionData)data;

            if (target.TryGetComponent(out PlayerMovement playerMovement))
            {
                playerMovement.AddVerticalGasConsumptionMultiplier(gasConsumptionData.GetAmount());
                if (gasConsumptionData.GetNotifyHud())
                {
                    EffectDescription effectInfo = new EffectDescription()
                    {
                        name = gasConsumptionData.GetName(),
                        description = gasConsumptionData.GetDescription(),
                        icon = gasConsumptionData.GetIcon(),
                        duration = gasConsumptionData.GetDuration(),
                    };

                    GameEvents.RaiseAddPlayerStatusInfo(effectInfo);
                }

                if (gasConsumptionData.GetDuration() < 0)
                {
                    return;
                }

                CoroutineManager.InvokeOnEnd(gasConsumptionData.GetDuration(), () =>
                {
                    playerMovement.AddVerticalGasConsumptionMultiplier(gasConsumptionData.GetAmount() * -1);
                });
            }
        }
    }
}