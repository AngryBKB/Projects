using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class GameDatabaseContainer : Singleton<GameDatabaseContainer>
    {
        private readonly List<IGameDatabase> gameDatabases = new List<IGameDatabase>();

        //il post will make this `private`
        internal static void SetupInstances()
        {
            
        }
        
        public void Register(IGameDatabase gameDatabase)
        {
            gameDatabases.Add(gameDatabase);
        }

        public void Unregister(IGameDatabase gameDatabase)
        {
            gameDatabases.Remove(gameDatabase);
        }
        
        public async Task OnEnterGame()
        {
            SetupInstances();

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
        }
    }
}