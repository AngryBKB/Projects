using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Core;
using Framework.Logger;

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

        private void ClearGameDatabaseBeforeEnter()
        {
            if (gameDatabases.Count == 0)
            {
                return;
            }

            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    gameDatabase.Dispose();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            gameDatabases.Clear();
        }
        
        public async Task OnEnterGame()
        {
            ClearGameDatabaseBeforeEnter();
            RegisterInstances();

            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    gameDatabase.BeforePullData();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }

            var count = gameDatabases.Count;
            var tasks = new List<Task>(count);
            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    var task = gameDatabase.PullData();
                    tasks.Add(task);
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            try
            {
                await Task.WhenAll(tasks);
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
            
            // var pullTask = Task.WhenAll(tasks);
            // using (var timeout = new System.Threading.CancellationTokenSource())
            // {
            //     var pullTimeout = TimeSpan.FromSeconds(10);
            //     var delayTask = Task.Delay(pullTimeout, timeout.Token);
            //     var completed = await Task.WhenAny(pullTask, delayTask);
            //     if (completed != pullTask && !pullTask.IsCompleted)
            //     {
            //         Log.ErrorFormat("PullData timeout: {0}", pullTimeout);
            //         ObservePullTask(pullTask);
            //     }
            //     else
            //     {
            //         timeout.Cancel();
            //         try
            //         {
            //             await pullTask;
            //         }
            //         catch (Exception e)
            //         {
            //             Log.Exception(e);
            //         }
            //     }
            // }
            
            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    gameDatabase.AfterPullData();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
        }

        // private static void ObservePullTask(Task pullTask)
        // {
        //     pullTask.ContinueWith(task =>
        //     {
        //         if (task.IsFaulted)
        //         {
        //             Log.Exception(task.Exception);
        //         }
        //     }, TaskContinuationOptions.OnlyOnFaulted);
        // }
        
        public void OnExitGame()
        {
            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    gameDatabase.BeforeClearData();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    gameDatabase.ClearData();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    gameDatabase.AfterClearData();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            foreach (var gameDatabase in gameDatabases)
            {
                try
                {
                    gameDatabase.Dispose();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            gameDatabases.Clear();
        }
    }
}