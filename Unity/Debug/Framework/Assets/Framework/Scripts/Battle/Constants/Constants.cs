namespace Framework.Battle
{
    public static class Constants
    {
        public const int Numeric_Type_Base = 1 << 0;
        public const int Numeric_Type_Constant = 1 << 1;
        public const int Numeric_Type_Percentage = 1 << 2;

        public const int Property_Type_AttackPower = 1 << 0;

        public const int Modifier_Type_AttackPower_Base = (Property_Type_AttackPower << 16) | Numeric_Type_Base;
        public const int Modifier_Type_AttackPower_Constant = (Property_Type_AttackPower << 16) | Numeric_Type_Constant;
        public const int Modifier_Type_AttackPower_Percentage = (Property_Type_AttackPower << 16) | Numeric_Type_Percentage;
    }
}