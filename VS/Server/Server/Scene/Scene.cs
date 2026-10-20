using Examples.Lockstep;
using Framework.EntityComponent;

namespace Examples
{
    public class Scene : Entity
    {
        public SceneConfig config { get; private set; }

        private Scene(string name) : base(name)
        {
            
        }
        
        public static Scene Create(string name, SceneConfig config)
        {
            var scene = new Scene(name)
            {
                config = config
            };
            
            scene.SetupComponent();
            return scene;
        }

        private void SetupComponent()
        {
            AddComponent<SceneNetworkComponent>();
            AddComponent<PlayersComponent>();
            AddComponent<ChatComponent>();
            AddComponent<RoomsComponent>();
        }
    }
}