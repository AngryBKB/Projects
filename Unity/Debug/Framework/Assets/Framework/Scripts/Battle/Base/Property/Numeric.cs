using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Battle
{
    public class Numeric
    {
        public float totalValue { get; private set; }
        public float baseValue { get; private set; }
        public float constantValue { get; private set; }
        public float percentageValue { get; private set; }

        public void Init()
        {
            totalValue = 0;
            baseValue = 0;
            constantValue = 0;
            percentageValue = 0;
        }

        public void SetValue(int type, float value)
        {
            switch (type)
            {
                case Constants.Numeric_Type_Base:
                    baseValue = value;
                    break;
                case Constants.Numeric_Type_Constant:
                    constantValue = value;
                    break;
                case Constants.Numeric_Type_Percentage:
                    percentageValue = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
            
            Update();
        }

        public void AddValue(int type, float value)
        {
            switch (type)
            {
                case Constants.Numeric_Type_Base:
                    baseValue += value;
                    break;
                case Constants.Numeric_Type_Constant:
                    constantValue += value;
                    break;
                case Constants.Numeric_Type_Percentage:
                    percentageValue += value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
            
            Update();
        }
        
        public void RemoveValue(int type, float value)
        {
            switch (type)
            {
                case Constants.Numeric_Type_Base:
                    baseValue -= value;
                    break;
                case Constants.Numeric_Type_Constant:
                    constantValue -= value;
                    break;
                case Constants.Numeric_Type_Percentage:
                    percentageValue -= value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
            
            Update();
        }

        public void Update()
        {
            totalValue = (baseValue + constantValue) * (1 + percentageValue / 100);
        }
    }
}