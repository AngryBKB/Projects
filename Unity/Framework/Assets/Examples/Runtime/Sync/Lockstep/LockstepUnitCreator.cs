using Framework.ECS;

namespace Examples.Lockstep
{
    public static class LockstepUnitCreator
    {
        public static Unit CreateUnit(GamePlayerData data, LockstepWorld world)
        {
            Unit unit;
            if (data.id == Player.current.userID)
            {
                unit = new LockstepPlayerUnit(data, world);
                unit.SetLocalPlayer();
                unit.AddComponent<InputComponent>();
            }
            else
            {
                unit = new LockstepUnit(data.id, data.name, world);
            }
            
            return unit;
        }
    }
}