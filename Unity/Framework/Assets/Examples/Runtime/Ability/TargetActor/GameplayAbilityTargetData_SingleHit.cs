using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples.TargetActor
{
    public class GameplayAbilityTargetData_SingleHit : GameplayAbilityTargetData
    {
        private bool hasHitResult;
        private RaycastHit raycastHit;
        private readonly List<Actor> actors = new List<Actor>();
        
        public void AddHitResult(RaycastHit inRaycastHit)
        {
            if (hasHitResult)
            {
                return;
            }
            
            hasHitResult = true;
            raycastHit = inRaycastHit;

            if (raycastHit.collider.TryGetComponent(out Actor actor))
            {
                actors.Add(actor);
            }
        }

        public override bool HasHitResult()
        {
            return hasHitResult;
        }
        
        public override RaycastHit GetHitResult()
        {
            return raycastHit;
        }

        public override List<Actor> GetActors()
        {
            return actors;
        }
    }
}