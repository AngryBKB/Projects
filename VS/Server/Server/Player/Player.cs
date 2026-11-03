namespace Examples
{
    public class Player : PlayerBase
    {
        public readonly PlayerData playerData;
        public LoginSession loginSession;
        public bool keepRuntimeOnDisconnect;

        public override string userName
        {
            get
            {
                return playerData.name;
            }
        }
        
        public override int userID
        {
            get
            {
                return playerData.id;
            }
        }
        
        public override int exp
        {
            get
            {
                return playerData.exp;
            }
        }

        public Player(PlayerData playerData)
        {
            this.playerData = playerData;
        }
        
        public void OnPingTimeout()
        {
            session.Close();
        }

        public void OnKick()
        {
            session.Send(new S_Kicked());
            session.Close();
        }
    }
}