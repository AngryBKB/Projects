
namespace Framework.Gameplay
{
    public delegate TeamAttitude TeamAttitudeSolver(GenericTeamId a, GenericTeamId b);
    
    public static class GenericTeamUtils
    {
        public static TeamAttitudeSolver solver;
        public static TeamAttitude DefaultTeamAttitudeSolver(GenericTeamId a, GenericTeamId b)
        {
            return a == b ? TeamAttitude.Friendly : TeamAttitude.Hostile;
        }

        public static void SetupDefaultSolver()
        {
            solver = DefaultTeamAttitudeSolver;
        }

        public static TeamAttitude GetTeamAttitudeTowards(GenericTeamId a, GenericTeamId b)
        {
            if (solver != null)
            {
                return solver.Invoke(a, b);
            }

            return TeamAttitude.Neutral;
        }

        /** Retrieved owner attitude toward given Other object */
        public static TeamAttitude GetTeamAttitudeTowards(IGenericTeamInterface self, Actor right)
        {
            var otherTeam = (IGenericTeamInterface)right;
            return otherTeam != null ? GetTeamAttitudeTowards(self.GetGenericTeamId(), otherTeam.GetGenericTeamId()) : TeamAttitude.Neutral;
        }
        
        public static TeamAttitude GetTeamAttitudeTowards(GenericTeamId self, Actor right)
        {
            var otherTeam = (IGenericTeamInterface)right;
            return otherTeam != null ? GetTeamAttitudeTowards(self, otherTeam.GetGenericTeamId()) : TeamAttitude.Neutral;
        }
        
        public static TeamAttitude GetTeamAttitudeTowards(Actor left, Actor right)
        {
            var team = (IGenericTeamInterface)left;
            return team != null ? GetTeamAttitudeTowards(team, right) : TeamAttitude.Neutral;
        }
    }
}