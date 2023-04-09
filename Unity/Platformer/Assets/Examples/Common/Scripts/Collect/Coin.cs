using UnityEngine;

namespace Platformer.Example
{
    public class Coin : Collectable
    {
        [SerializeField]
        private GameObject effect;
        
        protected override void OnCollect(ICollector collector)
        {
            base.OnCollect(collector);
            if (collector is Pawn pawn)
            {
                var playerState = pawn.GetPlayerState();
                playerState.score += 1;

                if (effect != null)
                {
                    var go = Instantiate(effect);
                    var t = transform;
                    go.transform.SetPositionAndRotation(t.position, t.rotation);
                }
            }
        }
    }
}