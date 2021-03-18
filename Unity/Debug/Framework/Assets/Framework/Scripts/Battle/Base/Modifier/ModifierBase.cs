using System.Collections.Generic;
using Framework.Core;

namespace Framework.Battle
 {
     public abstract class ModifierBase
     {
         public int id;
         public string name;
         public float duration;
 
         public AbilityBase ability;
         public UnitBase caster;
         public UnitBase target;
 
         public virtual Dictionary<int, float> properties
         {
             get { return null; }
         }
         
         public virtual void OnCreate()
         {

         }
 
         public virtual void OnDestroy()
         {
             ability.owner.RemoveModifier(this);
         }
     }
 }