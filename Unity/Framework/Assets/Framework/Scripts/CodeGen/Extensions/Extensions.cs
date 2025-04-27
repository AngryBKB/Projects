using Framework.Hash;
using Mono.Cecil;

namespace Framework.CodeGen
{
    public static partial class Extensions
    {
        public static T GetField<T>(this CustomAttribute attribute, string name, T defaultValue)
        {
            foreach (var field in attribute.Fields)
            {
                if (field.Name == name)
                {
                    try
                    {
                        return (T)field.Argument.Value;
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            return defaultValue;
        }

        public static bool TryGetField<T>(this CustomAttribute attribute, string name, out T value)
        {
            foreach (var field in attribute.Fields)
            {
                if (field.Name == name)
                {
                    try
                    {
                        value = (T)field.Argument.Value;
                        return true;
                    }
                    catch
                    {
                        // ignored
                    }

                    break;
                }
            }
            
            value = default;
            return false;
        }
        
        public static uint GetReferenceHash(this MemberReference reference)
        {
            var str = string.Format("{0}/{1}", reference.Module.Name, reference.FullName);
            return XXHash.ToUint32(str);
        }
    }
}