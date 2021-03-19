namespace Framework.Battle
{
    public static class Constants
    {
        public const int Numeric_Base = 1;
        public const int Numeric_Constant = 2;
        public const int Numeric_Percentage = 3;

        public const int Property_AttackPower = 1;

        public const int Modifier_Property_AttackPower_Base = (Property_AttackPower << 16) | Numeric_Base;
        public const int Modifier_Property_AttackPower_Constant = (Property_AttackPower << 16) | Numeric_Constant;
        public const int Modifier_Property_AttackPower_Percentage = (Property_AttackPower << 16) | Numeric_Percentage;
    }
}