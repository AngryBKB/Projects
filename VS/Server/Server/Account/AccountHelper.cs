using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Framework.Network;
using Newtonsoft.Json;

namespace Examples
{
    public class AccountData
    {
        public string account;
        public string password;
        public int id;
        public string name;
        public int exp;
    }
    
    public static class AccountHelper
    {
        private const string AccountsFile = "Files/accounts.txt";

        public static async Task<AccountData> GetAccount(string account, string password)
        {
            AccountData result = null;
            if (File.Exists(AccountsFile))
            {
                var file = File.Open(AccountsFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                var _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                var accountDatas = JsonConvert.DeserializeObject<List<AccountData>>(str);
                if (accountDatas != null)
                {
                    foreach (var accountData in accountDatas)
                    {
                        if (accountData.account == account && accountData.password == password)
                        {
                            result = accountData;
                            break;
                        }
                    }   
                }
                
                file.Close();
            }

            return result;
        }
        
        public static async Task<AccountData> CreateAccount(string account, string password)
        {
            AccountData result = null;
            var exist = false;
            List<AccountData> accountDatas = null;
            if (File.Exists(AccountsFile))
            {
                var file = File.Open(AccountsFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                var _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                accountDatas = JsonConvert.DeserializeObject<List<AccountData>>(str);
                if (accountDatas != null)
                {
                    foreach (var accountData in accountDatas)
                    {
                        if (accountData.account == account)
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
                result = new AccountData();
                result.account = account;
                result.password = password;
                result.id = NetworkID.NextSafe();

                if (accountDatas == null)
                {
                    accountDatas = new List<AccountData>();
                }
                
                accountDatas.Add(result);

                var str = JsonConvert.SerializeObject(accountDatas);
                var bytes = Encoding.UTF8.GetBytes(str);
                var file = File.Open(AccountsFile, FileMode.Create, FileAccess.Write, FileShare.Write);
                await file.WriteAsync(bytes);
                file.Close();
            }
            
            return result;
        }
        
        public static async Task<AccountData> GetAccount(int id)
        {
            AccountData result = null;
            if (File.Exists(AccountsFile))
            {
                var file = File.Open(AccountsFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                var _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                var accountDatas = JsonConvert.DeserializeObject<List<AccountData>>(str);

                if (accountDatas != null)
                {
                    foreach (var accountData in accountDatas)
                    {
                        if (accountData.id == id)
                        {
                            result = accountData;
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