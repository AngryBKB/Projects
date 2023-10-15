using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Framework.Core;
using LitJson;

namespace Examples
{
    public static class AccountHelper
    {
        private const string PlayersFile = "Files/players.txt";

        public static async Task<PlayerData> GetPlayer(string account, string password)
        {
            PlayerData result = null;
            if (File.Exists(PlayersFile))
            {
                var file = File.Open(PlayersFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                var _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                var players = JsonMapper.ToObject<List<PlayerData>>(str);
                if (players != null)
                {
                    foreach (var player in players)
                    {
                        if (player.account == account && player.password == password)
                        {
                            result = player;
                            break;
                        }
                    }   
                }
                
                file.Close();
            }

            return result;
        }
        
        public static async Task<PlayerData> CreatePlayer(string account, string password)
        {
            PlayerData result = null;
            var exist = false;
            List<PlayerData> players = null;
            if (File.Exists(PlayersFile))
            {
                var file = File.Open(PlayersFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                var _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                players = JsonMapper.ToObject<List<PlayerData>>(str);
                if (players != null)
                {
                    foreach (var player in players)
                    {
                        if (player.account == account)
                        {
                            exist = true;
                            break;
                        }
                    }
                }

                file.Close();    
            }

            if (!exist)
            {
                result = new PlayerData();
                result.account = account;
                result.password = password;
                result.id = NetworkID.GenerateIDSafe();

                if (players == null)
                {
                    players = new List<PlayerData>();
                }
                
                players.Add(result);

                var str = JsonMapper.ToJson(players);
                var bytes = Encoding.UTF8.GetBytes(str);
                var file = File.Open(PlayersFile, FileMode.Create, FileAccess.Write, FileShare.Write);
                await file.WriteAsync(bytes);
                file.Close();
            }
            
            return result;
        }
        
        public static async Task<PlayerData> GetPlayer(int id)
        {
            PlayerData result = null;
            if (File.Exists(PlayersFile))
            {
                var file = File.Open(PlayersFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                var _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                var players = JsonMapper.ToObject<List<PlayerData>>(str);

                if (players != null)
                {
                    foreach (var player in players)
                    {
                        if (player.id == id)
                        {
                            result = player;
                            break;
                        }
                    }   
                }
                
                file.Close();
            }

            return result;
        }
    }
}