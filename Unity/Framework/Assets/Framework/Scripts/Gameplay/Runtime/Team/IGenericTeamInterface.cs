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
            var otherTeam = (IGenericTeamInterface)other;
            return otherTeam != null ? GenericTeamUtils.GetTeamAttitudeTowards(GetGenericTeamId(), otherTeam.GetGenericTeamId()) : TeamAttitude.Neutral;
        }
    }
}