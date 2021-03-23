using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Battle
{
    public abstract class AbilityBase : Object
    {
        public uint state { get; private set; }
        public UnitBase owner;
        protected int level;
        public float left;
        public float duration;

        public AbilityConfig config;
        public readonly Dictionary<int, float> values = new Dictionary<int, float>();
        
        public UnitBase caster
        {
            get { return owner; }
        }
        
        protected override void OnInit(params object[] args)
        {
            config = (AbilityConfig) args[0];
            state = Constants.Ability_State_Ready;
            values[0] = 3;
        }

        public virtual void OnAttach(UnitBase unit)
        {
            owner = unit;
        }
        
        public virtual void OnDetach()
        {
            owner = null;
        }

        public int GetLevel()
        {
            return level;
        }
        
        public void SetLevel(int lvl)
        {
            level = lvl;
            OnUpgrade();
        }

        protected override void OnUpdate()
        {
            switch (state)
            {
                case Constants.Ability_State_Ready:
                    break;
                case Constants.Ability_State_Spell:
                    break;
                case Constants.Ability_State_Cooldown:
                    left -= Time.deltaTime;
                    if (left <= 0)
                    {
                        state = Constants.Ability_State_Ready;
                        duration = 0;
                        left = 0;
                    }
                    break;
                case Constants.Ability_State_CastPoint:
                {
                    left -= Time.deltaTime;
                    if (left <= 0)
                    {
                        OnSpellStart();
                        state = Constants.Ability_State_Cooldown;
                        duration = config.cooldown;
                        left = duration;
                    }
                    break;
                }
                default:
                    throw new NotSupportedException();
            }
        }

        public void Spell()
        {
            if (level == 0)
            {
                return;
            }
            
            if (state == Constants.Ability_State_Ready)
            {
                if (config.castPoint <= 0)
                {
                    OnSpellStart();
                }
                else
                {
                    state = Constants.Ability_State_CastPoint;
                    duration = config.castPoint;
                    left = duration;
                }
            }
        }

        protected virtual void OnSpellStart()
        {
            
        }

        protected virtual void OnUpgrade()
        {
            
        }
    }
}