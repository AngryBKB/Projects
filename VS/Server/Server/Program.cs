using System;
using System.Runtime.InteropServices;
using System.Threading;
using CommandLine;
using Framework.ECS;
using Framework.Utils;

namespace Examples
{
    internal class Program
    {
        [DllImport("winmm")]
        static extern void timeBeginPeriod(int t);

        [DllImport("winmm")]
        static extern void timeEndPeriod(int t);

        private static bool exit;

        private static void Main(string[] args)
        {
            timeBeginPeriod(1);

            Options options = null;
            Parser.Default.ParseArguments<Options>(args)
                .WithNotParsed(err => throw new Exception(err.ToString()))
                .WithParsed(o => options = o);

            MessageTypeHelper.Init();

            var gameScene = Game.instance.GetScene();
            var scene = Scene.Create("Scene1", new SceneConfig() { ip = options.ip, port = options.port });
            scene.SetParent(gameScene);
            scene.AddComponent<PlayersComponent>();
            
            // scene = Scene.Create("Scene2", new SceneConfig() { ip = options.ip, port = options.port + 1 });
            // scene.SetParent(gameScene);
            // scene.AddComponent<PlayersComponent>();
            
            var thread = new Thread(Run);
            thread.Start();
            
            while (true)
            {
                if (exit)
                {
                    Game.instance.Close();
                }
                
                if (Game.instance.exit)
                {
                    break;
                }
                
                Thread.Sleep(1);
                Game.instance.Tick();
            }
            
            timeEndPeriod(1);
        }

        private static void Run()
        {
            while (true)
            {
                var line = Console.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                line = line.ToLower();
                if (line == "exit")
                {
                    foreach (var scene in Game.instance.GetScene().GetChilds<Scene>())
                    {
                        var players = scene.GetComponent<PlayersComponent>();
                        players.Foreach(palyer =>
                        {
                            var session = palyer.GetComponent<SessionComponent>();
                            session.Close();
                        });
                    }
                    
                    //Game.instance.Close();
                    exit = true;
                    break;
                }

                var s_input = new S_Input();
                s_input.input = line;
                var scenes = ListPool<Scene>.Get();
                Game.instance.GetScene().GetChilds(scenes);
                foreach (var scene in scenes)
                {
                    var players = scene.GetComponent<PlayersComponent>();
                    players.Foreach(palyer =>
                    {
                        var session = palyer.GetComponent<SessionComponent>();
                        session.Call(s_input);
                    });
                }

                ListPool<Scene>.Release(scenes);
            }
        }
    }
}