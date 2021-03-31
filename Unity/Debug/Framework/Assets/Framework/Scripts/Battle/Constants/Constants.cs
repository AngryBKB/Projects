namespace Framework.Battle
{
    public static class Constants
    {
        public const uint Numeric_Basic = 1;
        public const uint Numeric_Constant = 2;
        public const uint Numeric_Percentage = 3;

        public const uint Ability_State_Ready = 1; //无
        public const uint Ability_State_CastPoint = 2; //前摇
        public const uint Ability_State_Spell = 3; //施放,持续施法
        public const uint Ability_State_Cooldown = 4; //冷却

        public const uint Property_AttackPower = 1 << 16;

        public const uint State_None= 0;
        public const uint State_Rooted = 1 << 0;
        public const uint State_Silenced = 1 << 3;
        public const uint State_Stunned = 1 << 5;

        public const uint Unit_Event_StateChanged = 1;
        public const uint Unit_Event_AbilityExecuted = 2;
        public const uint Unit_Event_Death = 3;
        public const uint Unit_Event_Respawn = 4;

        public const uint Modifier_Property_AttackPower_Basic = Property_AttackPower | Numeric_Basic;
        public const uint Modifier_Property_AttackPower_Constant = Property_AttackPower | Numeric_Constant;
        public const uint Modifier_Property_AttackPower_Percentage = Property_AttackPower | Numeric_Percentage;
    }
}