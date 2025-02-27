using System.Collections.Generic;
using Mono.Cecil.Cil;

namespace Framework.CodeGen
{
    public partial class Extensions
    {
        public static void AppendRange(this ILProcessor self, IEnumerable<Instruction> instructions)
        {
            foreach (var instruction in instructions)
            {
                self.Append(instruction);
            }
        }
    }
}