using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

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
                var types1 = from type in Assembly.Load("Examples.Runtime").GetTypes()
                    where type.Namespace == "Examples" select type;
                
                var types2 = from type in Assembly.Load("Framework.Core").GetTypes()
                    where type.Namespace == "Framework.Core" select type;
                
                var types3 = from type in Assembly.Load("Framework.Battle").GetTypes()
                    where type.Namespace == "Framework.Battle" select type;
                
                var types4 = from type in Assembly.Load("Framework.Extension").GetTypes()
                    where type.Namespace == "Framework.Extension" select type; 
                
                return types1.Concat(types2).Concat(types3).Concat(types4).ToArray();
            }
        }
    }
}