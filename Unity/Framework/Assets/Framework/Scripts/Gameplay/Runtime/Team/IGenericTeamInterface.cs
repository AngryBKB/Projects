using Framework.Gameplay;

namespace Examples
{
    public interface IGenericTeamInterface
    {
        /** Assigns Team Agent to given TeamID */
        void SetGenericTeamId(GenericTeamId newTeamId) { }

        /** Retrieve team identifier in form of FGenericTeamId */
        GenericTeamId GetGenericTeamId()
        {
            return GenericTeamId.noTeam;
        }

        /** Retrieved owner attitude toward given Other object */
        TeamAttitude GetTeamAttitudeTowards(Actor other)
        {
            return GenericTeamUtils.GetTeamAttitudeTowards(this, other);
        }
    }
}