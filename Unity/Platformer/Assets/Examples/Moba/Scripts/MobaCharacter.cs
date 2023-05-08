
using UnityEngine;

namespace Platformer.Example.Moba
{
    public class MobaCharacter : Character
    {
        public override Transform GetFollow()
        {
            return transform.Find("Model/Follow");
        }
    }
}
