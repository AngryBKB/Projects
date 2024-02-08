using System;
using Framework.ECS;
using Framework.Logger;

namespace Examples
{
    public class Game
    {
        public static readonly Game instance = new Game();
        
        public bool exit;
        public Entity root { get; private set; }
        private FixedUpdate fixedUpdate;

        private Game()
        {
            var time = (DateTime.UtcNow - Time.dt19700101).TotalSeconds;
            Time.time = time;
            Time.lastTime = time;
            Time.timeSinceStartup = time;

            root = new Entity(nameof(root));
            
            fixedUpdate = new FixedUpdate(50);
            fixedUpdate.onTick += FixedUpdate;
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

        public void Close()
        {
            // ObjectBase.Destroy(root);
            root = null;
            
            fixedUpdate.onTick -= FixedUpdate;
            fixedUpdate = null;
            exit = true;

            try
            {
                EntitySystem.current.Destroy();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }
    }
}