#region Auto Generated, Dont Modify!
using System;
using System.Collections.Generic;
using Framework.Core;

namespace Examples.Lockstep
{
	public static partial class CommandTypeHelper
	{
		public static void GenerateInit()
		{
			typeCodes = new Dictionary<Type, ushort>(3);
			typeCodes.Add(typeof(Examples.Lockstep.MoveCommand), 1);
			typeCodes.Add(typeof(Examples.Lockstep.SpawnCommand), 3);
			typeCodes.Add(typeof(Examples.Lockstep.SprintCommand), 2);

			codeTypes = new Dictionary<ushort, Type>(3);
			codeTypes.Add(1, typeof(Examples.Lockstep.MoveCommand));
			codeTypes.Add(3, typeof(Examples.Lockstep.SpawnCommand));
			codeTypes.Add(2, typeof(Examples.Lockstep.SprintCommand));

		}
	}
}
#endregion