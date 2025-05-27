using Framework.Gameplay;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayCue/GameplayCueNotify_HitImpact", fileName = nameof(GameplayCueNotify_HitImpact))]
    public class GameplayCueNotify_HitImpact : GameplayCueNotify_Static
    {
        [SerializeField]
        private GameObject impactParticle;
        
        public override bool HandlesEvent(GameplayCueEvent type)
        {
            return type == GameplayCueEvent.Executed;
        }

        protected override void OnExecuted(Actor target, in GameplayCueParameters parameters)
        {
            if (impactParticle == null)
            {
                return;
            }

            if (target != null)
            {
                var tran = target.transform;
                var position = tran.position;
                var rotation = tran.rotation;

                Instantiate(impactParticle, position, rotation);
            }
        }
    }
}