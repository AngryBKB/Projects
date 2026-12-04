using UnityEngine;

namespace Examples
{
    public class QuadTreePlayerMovement : PlayerMovement
    {
        protected override void Move()
        {
            var input = new Vector2(ExampleInput.Horizontal, ExampleInput.Vertical);
            input = Vector2.ClampMagnitude(input, 1);
            cachedTransform.position += (Vector3)(input * (speed * Time.deltaTime));
        }
    }
}