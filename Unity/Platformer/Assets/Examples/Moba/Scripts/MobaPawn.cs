using UnityEngine;

namespace Platformer.Example.Moba
{
    public class MobaPawn : Pawn
    {
        public override Transform GetFollow()
        {
            return transform.Find("Follow");
        }
    }
}