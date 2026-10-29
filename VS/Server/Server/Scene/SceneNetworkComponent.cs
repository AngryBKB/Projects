namespace Examples
{
    public class SceneNetworkComponent : NetworkComponent
    {
        public override void Awake()
        {
            base.Awake();
            Setup(Game.globalOptions.protocol);
            // serializer = new MessageSerializer();
            // dispatcher = new MessageDispatcher();
        }

        public void StartAccept()
        {
            var scene = (Scene)entity;
            Accept(scene.config.ipEndPoint);
        }
    }
}