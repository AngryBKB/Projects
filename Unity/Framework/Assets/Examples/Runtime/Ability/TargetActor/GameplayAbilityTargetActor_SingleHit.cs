using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples.TargetActor
{
    public class GameplayAbilityTargetActor_SingleHit : GameplayAbilityTargetActor
    {
        private static readonly RaycastHit[] hits = new RaycastHit[1];

        [SerializeField]
        private GameTargetAbilityCursor cursor;
        
        private void Update()
        {
            var pawn = (Pawn)ability.GetAvatarActorFromActorInfo();
            var hitCount = InputPositionRaycast(pawn, hits);
            if (hitCount > 0)
            {
                cursor.ShowValidCursor();
            }
            else
            {
                cursor.ShowInvalidCursor();
            }
        }

        public override void ConfirmTargetingAndContinue()
        {
            var pawn = (Pawn)ability.GetAvatarActorFromActorInfo();
            var hitCount = InputPositionRaycast(pawn, hits);
            if (hitCount > 0)
            {
                var hit = hits[0];
                var data = new GameplayAbilityTargetData_SingleHit();
                data.AddHitResult(hit);
                    
                var handle = new GameplayAbilityTargetDataHandle(data);
                onTargetDataReady?.Invoke(handle);
            }
        }

        private static int InputPositionRaycast(Pawn pawn, RaycastHit[] caches, float maxDistance = 5000)
        {
            var cachedCamera = pawn.GetController().GetCamera();
            var ray = cachedCamera.ScreenPointToRay(ExampleInput.MousePosition);
            var hitCount = Physics.RaycastNonAlloc(ray, caches, maxDistance);
            return hitCount;
        }
    }
}