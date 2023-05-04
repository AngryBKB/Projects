using UnityEngine;

namespace Platformer.Example
{
    public class Coin : Collectable
    {
        [SerializeField]
        private int num = 1;
        
        [SerializeField]
        private GameObject effect;
        
        protected override void OnCollect(ICollector collector)
        {
            base.OnCollect(collector);
            if (collector is Pawn pawn)
            {
                var playerState = pawn.GetPlayerState();
                playerState.AddScore(num);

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