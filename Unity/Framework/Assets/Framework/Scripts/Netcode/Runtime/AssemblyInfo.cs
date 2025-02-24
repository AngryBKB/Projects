using System.Runtime.CompilerServices;

//#if UNITY_EDITOR
[assembly: InternalsVisibleTo("Framework.Netcode.Editor")]
[assembly: InternalsVisibleTo("Examples.Runtime")]
[assembly: InternalsVisibleTo("Unity.Framework.Netcode.CodeGen")]
//#endif // UNITY_EDITOR