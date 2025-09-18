using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples.TargetActor
{
    public class GameplayAbilityTargetActor_SingleHit : GameplayAbilityTargetActor
    {
        private static readonly RaycastHit[] hits = new RaycastHit[1];
        
        public override void ConfirmTargetingAndContinue()
        {
            var pawn = (Pawn)ability.GetAvatarActorFromActorInfo();
            var cachedCamera = pawn.GetController().GetCamera();
            
            var ray = cachedCamera.ScreenPointToRay(Input.mousePosition);
            var hitCount = Physics.RaycastNonAlloc(ray, hits, 5000);
            if (hitCount > 0)
            {
                var hit = hits[0];
                var data = new GameplayAbilityTargetData_SingleHit();
                data.AddHitResult(hit);
                    
                var handle = new GameplayAbilityTargetDataHandle(data);
                onTargetDataReady?.Invoke(handle);
            }
        }
    }
}