using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class GameDatabaseContainer : Singleton<GameDatabaseContainer>
    {
        private readonly List<IGameDatabase> gameDatabases = new List<IGameDatabase>();

        //il post will make this `private`
        internal void RegisterInstances()
        {
            
        }

        //il post will make this `private`
        internal void Register<T>() where T : GameDatabase<T>
        {
            var t = SingletonCreator.CreateInstance<T>();
            if (t != null)
            {
                gameDatabases.Add(t);
                GameDatabase<T>.Instance = t;
            }
        }
        
        public async Task OnEnterGame()
        {
            RegisterInstances();

            var count = gameDatabases.Count;
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                gameDatabase.BeforePullData();
            }
            
            var tasks = new Task[count];
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                var task = gameDatabase.PullData();
                tasks[i] = task;
            }
            
            await Task.WhenAll(tasks);
            
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                gameDatabase.AfterPullData();
            }
        }

        public void OnExitGame()
        {
            var count = gameDatabases.Count;
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                gameDatabase.BeforeClearData();
            }
            
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                gameDatabase.ClearData();
            }
            
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                gameDatabase.AfterClearData();
            }
            
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                gameDatabase.Dispose();
            }
            
            gameDatabases.Clear();
        }
    }
}