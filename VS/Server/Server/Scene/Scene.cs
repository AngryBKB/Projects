using Framework.ECS;

namespace Examples
{
    public class Scene : Entity
    {
        public SceneConfig config { get; private set; }

        public Scene(string name) : base(name)
        {
            
        }
        
        public static Scene Create(string name, SceneConfig config)
        {
            var scene = new Scene(name)
            {
                config = config
            };
            
            scene.AddComponent<SceneNetworkComponent>();
            return scene;
        }
    }
}