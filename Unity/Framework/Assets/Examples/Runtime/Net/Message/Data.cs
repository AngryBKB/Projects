
namespace Examples
{
#if Server
    public class AccountData
    {
        public string account;
        public string password;
        public PlayerData playerData;
    }
#endif

    public class PlayerData
    {
        public int id;
        public string name;
        public int exp;
    }
}