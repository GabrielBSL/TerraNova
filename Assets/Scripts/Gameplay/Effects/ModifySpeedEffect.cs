using TNova.Core.Coroutines;
using TNova.Core.Effects;
using TNova.Events;
using TNova.Gameplay.Effects.Data;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Effects
{
    [CreateAssetMenu(menuName = "TerraNova/Effects/Modify Speed")]
    public class ModifySpeedEffect : Effect
    {
        public override System.Type GetDataType() => typeof(ModifySpeedData);

        public override void Apply(GameObject target, EffectData data)
        {
            var speedData = (ModifySpeedData)data;
            
            if(target.TryGetComponent(out PlayerMovement playerMovement))
            {
                playerMovement.AddHorizontalMultiplier(speedData.GetAmount());
                if (speedData.GetNotifyHud())
                {
                    EffectDescription effectInfo = new EffectDescription()
                    {
                        name = speedData.GetName(),
                        description = speedData.GetDescription(),
                        icon = speedData.GetIcon(),
                        duration = speedData.GetDuration(),
                    };

                    GameEvents.RaiseAddPlayerStatusInfo(effectInfo);
                }
            
                if (speedData.GetDuration() < 0)
                {
                    return;
                }

                CoroutineManager.InvokeOnEnd(speedData.GetDuration(), () => 
                    { 
                        playerMovement.AddHorizontalMultiplier(speedData.GetAmount() * -1); 
                    });
            }
        }
    }
}
