using System.Net;
using UnityEngine;

namespace Examples
{
    public class Player : PlayerBase
    {
        public static Player current;

        public static void Setup()
        {
            current = new Player();
        }
        
        public void InitFromServer(PlayerData player)
        {
            userID = player.id;
            userName = player.name;
            exp = player.exp;
        }

        public void InitLocalInfo()
        {
            userName = Dns.GetHostName() + Random.Range(1, 100);
        }

        public void SetId(int newId)
        {
            userID = newId;
        }
    }
}