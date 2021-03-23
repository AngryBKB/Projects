using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Battle
{
    public class Numeric
    {
        public float total { get; private set; }
        public float basic { get; private set; }
        public float constant { get; private set; }
        public float percentage { get; private set; }

        public void Init()
        {
            total = 0;
            basic = 0;
            constant = 0;
            percentage = 0;
        }

        public void SetValue(uint type, float value)
        {
            switch (type)
            {
                case Constants.Numeric_Basic:
                    basic = value;
                    break;
                case Constants.Numeric_Constant:
                    constant = value;
                    break;
                case Constants.Numeric_Percentage:
                    percentage = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
            
            Update();
        }

        public void AddValue(uint type, float value)
        {
            switch (type)
            {
                case Constants.Numeric_Basic:
                    basic += value;
                    break;
                case Constants.Numeric_Constant:
                    constant += value;
                    break;
                case Constants.Numeric_Percentage:
                    percentage += value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
            
            Update();
        }
        
        public void RemoveValue(uint type, float value)
        {
            switch (type)
            {
                case Constants.Numeric_Basic:
                    basic -= value;
                    break;
                case Constants.Numeric_Constant:
                    constant -= value;
                    break;
                case Constants.Numeric_Percentage:
                    percentage -= value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
            
            Update();
        }

        public void Update()
        {
            total = (basic + constant) * (1 + percentage / 100);
        }
    }
}