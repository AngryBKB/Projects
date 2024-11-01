using Framework.ECS;

namespace Examples
{
    public class TransformComponent : ComponentBase
    {
        public LVector3 position = LVector3.zero;
        public LVector3 direction = LVector3.forward;

        public void Move(LVector3 move)
        {
            position += move;
        }
    }
}