using Framework.Entity;

namespace Examples
{
    public class Player : Entity
    {
#if !Server
        public static Player current;
#endif

        public Player() : base(nameof(Player))
        {
            
        }
    }
}