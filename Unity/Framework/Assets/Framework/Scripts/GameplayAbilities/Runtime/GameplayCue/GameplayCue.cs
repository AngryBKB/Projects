using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayCueNotify
    {
        public GameplayTag gameplayCueTag;
        
        public virtual bool HandlesEvent(GameplayCueEvent type)
        {
            return true;
        }
    }

    public class GameplayCueNotify_Static : GameplayCueNotify
    {
    }

    public class GameplayCueNotify_Actor : GameplayCueNotify
    {
    }
    
    public struct GameplayCueNotifyData
    {
        public GameplayTag gameplayCueTag;
        public string gameplayCuePath;
        public GameplayCueNotify gameplayCueNotify;
        public int index;
    }

    /** Indicates what type of action happend to a specific gameplay cue tag. Sometimes you will get multiple events at once */
    public enum GameplayCueEvent
    {
        /** Called when GameplayCue is activated */
        OnActive,

        /** Called when GameplayCue is active, even if it wasn't actually just applied (Join in progress, etc) */
        WhileActive,

        /** Called when a GameplayCue is executed: instant effects or periodic tick */
        Executed,

        /** Called when GameplayCue is removed */
        Removed
    }
}