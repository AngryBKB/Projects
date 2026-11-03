using System;
using System.Runtime.InteropServices;
using System.Threading;
using CommandLine;
using Framework.Logger;
using Framework.Pool;

namespace Examples
{
    internal class Program
    {
        [DllImport("winmm")]
        private static extern void timeBeginPeriod(int t);

        [DllImport("winmm")]
        private static extern void timeEndPeriod(int t);

        private static bool exit;

        private static void Main(string[] args)
        {
            kcp2k.Log.Info = Log.Debug;
            kcp2k.Log.Warning = Log.Warning;
            kcp2k.Log.Error = Log.Error;
            
            timeBeginPeriod(1);

            Options options = null;
            Parser.Default.ParseArguments<Options>(args)
                .WithNotParsed(err => throw new Exception(err.ToString()))
                .WithParsed(o => options = o);
            Game.globalOptions = options;

            MessageTypeHelper.Init();

            var root = Game.instance.root;
            
            var scene = Scene.Create("Scene1", new SceneConfig() { ip = options.ip, port = options.port });
            scene.SetParent(root);
            
            // scene = Scene.Create("Scene2", new SceneConfig() { ip = options.ip, port = options.port + 1 });
            // scene.SetParent(root);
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
            
            Log.Dispose();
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
                
                if (string.Equals(line, "exit", StringComparison.CurrentCultureIgnoreCase))
                {
                    foreach (var scene in Game.instance.root.GetChilds<Scene>())
                    {
                        var players = scene.GetComponent<PlayersComponent>();
                        players.CloseAll();
                    }
                    
                    //Game.instance.Close();
                    exit = true;
                    break;
                }

                if (string.Equals(line, "kick", StringComparison.CurrentCultureIgnoreCase))
                {
                    foreach (var scene in Game.instance.root.GetChilds<Scene>())
                    {
                        var players = scene.GetComponent<PlayersComponent>();
                        players.CloseAll();
                    }
                    continue;
                }

                var s_input = new S_Input();
                s_input.input = line;
                var scenes = ListPool<Scene>.Get();
                Game.instance.root.GetChilds(scenes);
                foreach (var scene in scenes)
                {
                    var players = scene.GetComponent<PlayersComponent>();
                    players.SendToAll(s_input);
                }

                ListPool<Scene>.Release(scenes);
            }
        }
    }
}