using System;
using Framework.Core;
using Framework.ECS;

namespace Examples
{
    public class Game
    {
        public static readonly Game instance = new Game();
        
        public bool exit;
        private Scene scene;
        private FixedUpdate fixedUpdate;

        private Game()
        {
            var time = (DateTime.UtcNow - Time.dt19700101).TotalSeconds;
            Time.time = time;
            Time.lastTime = time;
            Time.timeSinceStartup = time;

            scene = new Scene(nameof(Game));
            
            fixedUpdate = new FixedUpdate(50);
            fixedUpdate.actions += FixedUpdate;
        }

        public void Tick()
        {
            Time.time = (DateTime.UtcNow - Time.dt19700101).TotalSeconds;
            Time.deltaTime = (float)(Time.time - Time.lastTime);
            Time.lastTime = Time.time;
            
            Update();
            LateUpdate();
            fixedUpdate.Update();
        }
        
        public void Update()
        {
            try
            {
                EntitySystem.current.Update();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        public void LateUpdate()
        {
            try
            {
                EntitySystem.current.LateUpdate();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        public void FixedUpdate(float deltaTime)
        {
            Time.fixedDeltaTime = deltaTime;
            try
            {
                EntitySystem.current.FixedUpdate();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        public Scene GetScene()
        {
            return scene;
        }

        public void Close()
        {
            ObjectBase.Destroy(scene);
            scene = null;
            
            fixedUpdate.actions -= FixedUpdate;
            fixedUpdate = null;
            exit = true;
            
            EntitySystem.current.Destroy();
        }
    }
}