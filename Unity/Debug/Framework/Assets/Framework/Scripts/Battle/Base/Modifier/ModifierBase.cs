using System.Collections.Generic;
using UnityEngine;

namespace Framework.Battle
 {
     public abstract class ModifierBase : Object
     {
         public int id;
         public string name;
         
         public float left;

         private float m_duration;

         public float duration
         {
             get { return m_duration; }
             set
             {
                 m_duration = value;
                 left = m_duration;
             }
         }
         
         public AbilityBase ability;

         public virtual Dictionary<uint, float> modifiedProperties
         {
             get { return null; }
         }

         protected override void OnInit(params object[] args)
         {
             ability = (AbilityBase) args[0];
         }

         public virtual void OnRefresh()
         {
             
         }

         protected override void OnDestroy()
         {
             ability.owner.RemoveModifier(this);
         }

         protected override void OnUpdate()
         {
             if (Mathf.Approximately(duration, -1))
             {
                 return;
             }
             
             if (left > 0)
             {
                 left -= Time.deltaTime;
             }
             else
             {
                 Destroy(this);
             }
         }
     }
 }