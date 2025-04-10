using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples.TargetActor
{
    public class GameplayAbilityTargetActor_SingleHit : GameplayAbilityTargetActor
    {
        private Camera cachedCamera;
        private readonly RaycastHit[] hits = new RaycastHit[1];
        
        private void Awake()
        {
            cachedCamera = FindObjectOfType<Camera>();
        }

        public override void ConfirmTargetingAndContinue()
        {
            var ray = cachedCamera.ScreenPointToRay(Input.mousePosition);
            var hitCount = Physics.RaycastNonAlloc(ray, hits, 1000);
            if (hitCount > 0)
            {
                var hit = hits[0];
                if (hit.collider.gameObject.TryGetComponent(out Actor actor))
                {
                    var data = new GameplayAbilityTargetData_SingleHit();
                    data.AddHitResult(hit);
                    
                    var handle = new GameplayAbilityTargetDataHandle(data);
                    onTargetDataReady?.Invoke(handle);
                }
            }
        }
    }
}