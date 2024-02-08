using Framework.ECS;

namespace Examples
{
    public class TransformComponent : ComponentBase
    {
        public LVector3 position = LVector3.zero;

        public void Move(LVector3 move)
        {
            position += move;
        }
    }
}