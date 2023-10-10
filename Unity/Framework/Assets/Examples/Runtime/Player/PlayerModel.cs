namespace Examples
{
    public class PlayerModel
    {
        public static readonly PlayerModel instance = new PlayerModel();
        
        public Player player { get; private set; }

        public void SetPlayer(Player p)
        {
            player = p;
        }
    }
}