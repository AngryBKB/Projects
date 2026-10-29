using System;
using Framework.EntityComponent;
using Framework.Logger;

namespace Examples
{
    public class Game
    {
        public static readonly Game instance = new Game();
        public static Options globalOptions;
        
        public bool exit;
        public Entity root { get; private set; }
        private FixedUpdate fixedUpdate;

        private Game()
        {
            Time.Init();
            root = new Entity(nameof(root));

            fixedUpdate = new FixedUpdate(50);
            fixedUpdate.onTick += FixedUpdate;
        }

        public void Tick()
        {
            Time.Tick();
            GameThread.Run();
            Update();
            LateUpdate();
            fixedUpdate.Update();
        }

        private static void Update()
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

        private static void LateUpdate()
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

        private static void FixedUpdate(float deltaTime)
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