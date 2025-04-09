using UnityEngine;

namespace Examples
{
    public class QuadTreePlayerController : PlayerController
    {
        protected override void Move()
        {
            var input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            input = Vector2.ClampMagnitude(input, 1);
            cachedTransform.position += (Vector3)(input * (speed * Time.deltaTime));
        }
    }
}