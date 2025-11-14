using Examples.Cursor;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples.TargetActor
{
    public class GameplayAbilityTargetActor_SingleHit : GameplayAbilityTargetActor
    {
        private static readonly RaycastHit[] hits = new RaycastHit[1];

        private void Update()
        {
            var pawn = (Pawn)ability.GetAvatarActorFromActorInfo();
            var hitCount = InputPositionRaycast(pawn, hits);
            if (hitCount > 0)
            {
                GameCursor.Instance.SetCursorType(CursorType.Ability);
            }
            else
            {
                GameCursor.Instance.SetCursorType(CursorType.AbilityIllegal);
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
            var ray = cachedCamera.ScreenPointToRay(Input.mousePosition);
            var hitCount = Physics.RaycastNonAlloc(ray, caches, maxDistance);
            return hitCount;
        }
    }
}