using Framework.GameplayTags;

namespace Examples
{
    public static class RPGGameplayTags
    {
        public static readonly GameplayTag Ability;
        public static readonly GameplayTag Ability_Common_Cooldown;
        public static readonly GameplayTag Ability_Attack;
        public static readonly GameplayTag Ability_Attack_Cooldown;
        public static readonly GameplayTag Ability_Death;
        public static readonly GameplayTag Ability_Death_Cooldown;
        
        public static readonly GameplayTag Effect;
        public static readonly GameplayTag Effect_Ability;
        
        public static readonly GameplayTag Effect_Remove_OnSpawn;
        public static readonly GameplayTag Effect_Remove_OnDeath;
        
        public static readonly GameplayTag Effect_Shield;
        public static readonly GameplayTag Effect_Shield_Physical;
        public static readonly GameplayTag Effect_Shield_Magical;

        public static readonly GameplayTag Status;
        public static readonly GameplayTag Status_Death;
        public static readonly GameplayTag Status_Stunted;
        public static readonly GameplayTag Status_Silenced;
        public static readonly GameplayTag Status_Rooted;
        public static readonly GameplayTag Status_Reincarnate;
        
        public static readonly GameplayTag Damage;
        public static readonly GameplayTag Damage_Physical;
        public static readonly GameplayTag Damage_Magical;
        public static readonly GameplayTag Damage_Pure;

        public static readonly GameplayTag Event_Health_Out;
        public static readonly GameplayTag Event_Attack_Started;
        public static readonly GameplayTag Event_Attack_Landed;
        public static readonly GameplayTag Event_Attack_Finished;
        public static readonly GameplayTag Event_Death;
        public static readonly GameplayTag Event_Death_Dying;
        public static readonly GameplayTag Event_Death_Died;
        public static readonly GameplayTag Event_Spawn;
        public static readonly GameplayTag Event_Spawn_Spawning;
        public static readonly GameplayTag Event_Spawn_Spawned;
        public static readonly GameplayTag Event_Damage;
        public static readonly GameplayTag Event_Damage_Taken;
        
        public static readonly GameplayTag SetByCaller_Exp;

        public static readonly GameplayTag Immunity;
        
        public static readonly GameplayTag UI_Hide;

        public static readonly GameplayTag GameplayCue;
        public static readonly GameplayTag GameplayCue_LevelUp;

        static RPGGameplayTags()
        {
            Ability = GameplayTag.RequestGameplayTag("Ability");
            Ability_Common_Cooldown = GameplayTag.RequestGameplayTag("Ability.Common.Cooldown");
            Ability_Attack = GameplayTag.RequestGameplayTag("Ability.Attack");
            Ability_Attack_Cooldown = GameplayTag.RequestGameplayTag("Ability.Attack.Cooldown");
            Ability_Death = GameplayTag.RequestGameplayTag("Ability.Death");
            Ability_Death_Cooldown = GameplayTag.RequestGameplayTag("Ability.Death.Cooldown");
            
            Effect = GameplayTag.RequestGameplayTag("Effect");
            Effect_Ability = GameplayTag.RequestGameplayTag("Effect.Ability");
            
            Effect_Remove_OnSpawn = GameplayTag.RequestGameplayTag("Effect.Remove.OnSpawn");
            Effect_Remove_OnDeath = GameplayTag.RequestGameplayTag("Effect.Remove.OnDeath");
            
            Effect_Shield = GameplayTag.RequestGameplayTag("Effect.Shield");
            Effect_Shield_Physical = GameplayTag.RequestGameplayTag("Effect.Shield.Physical");
            Effect_Shield_Magical = GameplayTag.RequestGameplayTag("Effect.Shield.Magical");
            
            Status = GameplayTag.RequestGameplayTag("Status");
            Status_Death = GameplayTag.RequestGameplayTag("Status.Death");
            Status_Stunted = GameplayTag.RequestGameplayTag("Status.Stunted");
            Status_Silenced = GameplayTag.RequestGameplayTag("Status.Silenced");
            Status_Rooted = GameplayTag.RequestGameplayTag("Status.Rooted");
            Status_Reincarnate = GameplayTag.RequestGameplayTag("Status.Reincarnate");
            
            Damage = GameplayTag.RequestGameplayTag("Damage");
            Damage_Physical = GameplayTag.RequestGameplayTag("Damage.Physical");
            Damage_Magical = GameplayTag.RequestGameplayTag("Damage.Magical");
            Damage_Pure = GameplayTag.RequestGameplayTag("Damage.Pure");
            
            Event_Health_Out = GameplayTag.RequestGameplayTag("Event.Health.Out");
            Event_Attack_Started = GameplayTag.RequestGameplayTag("Event.Attack.Started");
            Event_Attack_Landed = GameplayTag.RequestGameplayTag("Event.Attack.Landed");
            Event_Attack_Finished = GameplayTag.RequestGameplayTag("Event.Attack.Finished");
            Event_Death = GameplayTag.RequestGameplayTag("Event.Death");
            Event_Death_Dying = GameplayTag.RequestGameplayTag("Event.Death.Dying");
            Event_Death_Died = GameplayTag.RequestGameplayTag("Event.Death.Died");
            Event_Spawn = GameplayTag.RequestGameplayTag("Event.Spawn");
            Event_Spawn_Spawning = GameplayTag.RequestGameplayTag("Event.Spawn.Spawning");
            Event_Spawn_Spawned = GameplayTag.RequestGameplayTag("Event.Spawn.Spawned");
            Event_Damage = GameplayTag.RequestGameplayTag("Event.Damage");
            Event_Damage_Taken = GameplayTag.RequestGameplayTag("Event.Damage.Taken");
            
            SetByCaller_Exp = GameplayTag.RequestGameplayTag("SetByCaller.Exp");
            
            //Immunity = GameplayTag.RequestGameplayTag("Immunity");

            UI_Hide = GameplayTag.RequestGameplayTag("UI.Hide");
            
            GameplayCue = GameplayTag.RequestGameplayTag("GameplayCue");
            GameplayCue_LevelUp = GameplayTag.RequestGameplayTag("GameplayCue.LevelUp");
        }
    }
}