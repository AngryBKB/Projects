using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace IFix
{
    [Configure]
    public static class IFixConfig
    {
        [IFix]
        private static IEnumerable<Type> Types
        {
            get
            {
                var types1 = from type in Assembly.Load("Assembly-CSharp").GetTypes()
                    where type.Namespace == "Examples" select type;
                
                var types2 = from type in Assembly.Load("Framework.Core").GetTypes()
                    where type.Namespace == "Framework.Core" select type;

                types1 = types1.Concat(types2).ToArray();
  
                return types1;
            }
        }
    }
}