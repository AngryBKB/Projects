using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class GameDatabaseContainer : Singleton<GameDatabaseContainer>
    {
        private readonly List<IGameDatabase> gameDatabases = new List<IGameDatabase>();

        public override void Awake()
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
            foreach (var gameDatabase in gameDatabases)
            {
                gameDatabase.BeforePullData();
            }
            
            var count = gameDatabases.Count;
            var tasks = new Task[count];
            for (var i = 0; i < count; i++)
            {
                var gameDatabase = gameDatabases[i];
                var task = gameDatabase.PullData();
                tasks[i] = task;
            }
            
            await Task.WhenAll(tasks);
            
            foreach (var gameDatabase in gameDatabases)
            {
                gameDatabase.AfterPullData();
            }
        }

        public void OnExitGame()
        {
            foreach (var gameDatabase in gameDatabases)
            {
                gameDatabase.BeforeClearData();
            }
            
            foreach (var gameDatabase in gameDatabases)
            {
                gameDatabase.ClearData();
            }
            
            foreach (var gameDatabase in gameDatabases)
            {
                gameDatabase.AfterClearData();
            }
        }
    }
}