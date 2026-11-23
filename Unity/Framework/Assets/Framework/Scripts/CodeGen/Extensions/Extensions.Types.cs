using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;

namespace Framework.CodeGen
{
    public static partial class Extensions
    {
        public static ILogger log;
        
        public enum PrimitiveType
        {
            Byte,
            SByte,
            Int16,
            UInt16,
            Int32,
            UInt32,
            Int64,
            UInt64,
            Float,
            Double,
            Decimal,
            Char,
            Boolean,
            String,
            Enum,
        }

        private static readonly Dictionary<PrimitiveType, string> primitiveTypes = new Dictionary<PrimitiveType, string>
        {
            { PrimitiveType.Byte, "System.Byte" },
            { PrimitiveType.SByte, "System.SByte" },
            { PrimitiveType.Int16, "System.Int16" },
            { PrimitiveType.UInt16, "System.UInt16" },
            { PrimitiveType.Int32, "System.Int32" },
            { PrimitiveType.UInt32, "System.UInt32" },
            { PrimitiveType.Int64, "System.Int64" },
            { PrimitiveType.UInt64, "System.UInt64" },
            { PrimitiveType.Float, "System.Float" },
            { PrimitiveType.Double, "System.Double" },
            { PrimitiveType.Decimal, "System.Decimal" },
            { PrimitiveType.Char, "System.Char" },
            { PrimitiveType.Boolean, "System.Boolean" },
            { PrimitiveType.String, "System.String" },
            { PrimitiveType.Enum, "System.Enum" }
        };
        
        public enum AccessLevel
        {
            Public,
            Internal,
            Protected,
            Private,
        }
        
        public static bool Is(this TypeReference self, string fullName)
        {
            return self.Cast(fullName) != null;
        }

        public static bool IsSubClassOf(this TypeReference self, string fullName)
        {
            var parent = self.Resolve().BaseType;
            return parent.Cast(fullName) != null;
        }

        public static TypeReference Cast(this TypeReference self, string fullName)
        {
            if (self == null || string.IsNullOrEmpty(fullName))
            {
                return null;
            }
            
            var current = self;
            while (current != null)
            {
                if (AreTypeDefinitionsEqual(current, fullName))
                {
                    return current;
                }
                
                var currentTypeDefinition = current.Resolve();
                if (currentTypeDefinition == null)
                {
                    return null;
                }
                
                foreach (var interfaceImplementation in currentTypeDefinition.Interfaces)
                {
                    var type = interfaceImplementation.InterfaceType;
                    if (AreTypeDefinitionsEqual(type, fullName))
                    {
                        return type;
                    }
                }

                current = currentTypeDefinition.BaseType;
            }
            
            return null;
        }
        
        public static bool Is(this TypeReference self, TypeReference typeReference)
        {
            return self.Cast(typeReference) != null;
        }

        public static bool IsSubClassOf(this TypeReference self, TypeReference typeReference)
        {
            var parent = self.Resolve().BaseType;
            return parent.Cast(typeReference) != null;
        }

        public static TypeReference Cast(this TypeReference self, TypeReference typeReference)
        {
            if (self == null || typeReference == null)
            {
                return null;
            }

            var typeDefinition = typeReference.Resolve();
            if (typeDefinition == null)
            {
                return null;
            }
            
            if (typeReference.HasGenericParameters)
            {
                return CastGenericDefinitionInternal(self, typeDefinition);
            }

            if (typeReference.IsGenericInstance)
            {
                return CastGenericReferenceInternal(self, typeReference);
            }

            return self.Cast(typeDefinition.FullName);
        }

        //泛型定义 List<T> IEnumerable<T>
        public static bool IsGenericDefinition(this TypeReference self, TypeDefinition typeDefinition)
        {
            if (self == null || typeDefinition == null)
            {
                return false;
            }

            return IsGenericDefinitionInternal(self, typeDefinition);
        }

        private static bool IsGenericDefinitionInternal(TypeReference self, TypeDefinition typeDefinition)
        {
            return CastGenericDefinitionInternal(self, typeDefinition) != null;
        }
        
        private static TypeReference CastGenericDefinitionInternal(TypeReference self, TypeDefinition typeDefinition)
        {
            var current = self;
            while (current != null)
            {
                if (AreTypeDefinitionsEqual(current, typeDefinition))
                {
                    return current;
                }

                var currentTypeDefinition = current.Resolve();
                if (currentTypeDefinition == null)
                {
                    return null;
                }

                foreach (var interfaceImplementation in currentTypeDefinition.Interfaces)
                {
                    var type = interfaceImplementation.InterfaceType;
                    if (AreTypeDefinitionsEqual(type, typeDefinition))
                    {
                        return type;
                    }
                }
                
                current = currentTypeDefinition.BaseType;
            }

            return null;
        }

        private static bool AreTypeDefinitionsEqual(TypeReference left, TypeDefinition right)
        {
            return right!= null && AreTypeDefinitionsEqual(left, right.FullName);
        }
        
        private static bool AreTypeDefinitionsEqual(TypeReference left, string right)
        {
            TypeDefinition typeDefinition;
            if (left.IsGenericInstance)
            {
                var elementType = left.GetElementType();
                if (elementType == null)
                {
                    return false;
                }
                
                typeDefinition = elementType.Resolve();
            }
            else
            {
                typeDefinition = left.Resolve();
            }

            return typeDefinition != null && typeDefinition.FullName == right;
        } 

        //泛型实例 List<int> IEnumerable<int>
        public static bool IsGenericReference(this TypeReference self, TypeReference typeReference)
        {
            if (self == null || typeReference == null || !typeReference.IsGenericInstance)
            {
                return false;
            }
            
            return IsGenericReferenceInternal(self, typeReference);
        }

        private static bool IsGenericReferenceInternal(TypeReference self, TypeReference typeReference)
        {
            return CastGenericReferenceInternal(self, typeReference) != null;
        }
        
        private static TypeReference CastGenericReferenceInternal(TypeReference self, TypeReference typeReference)
        {
            var current = self;
            while (current != null)
            {
                if (AreTypeReferencesEqual(current, typeReference))
                {
                    return current;
                }

                var currentTypeDefinition = current.Resolve();
                if (currentTypeDefinition == null)
                {
                    return null;
                }

                foreach (var interfaceImplementation in currentTypeDefinition.Interfaces)
                {
                    var type = interfaceImplementation.InterfaceType;
                    if (AreTypeReferencesEqual(type, typeReference))
                    {
                        return type;
                    }
                }
                
                current = currentTypeDefinition.BaseType;
            }

            return null;
        }
        
        private static bool AreTypeReferencesEqual(TypeReference left, TypeReference right)
        {
            if (left is GenericInstanceType genericInstanceTypeA && right is GenericInstanceType genericInstanceTypeB)
            {
                if (!AreTypeReferencesEqual(genericInstanceTypeA.GetElementType(), genericInstanceTypeB.GetElementType()))
                {
                    return false;
                }

                var count = genericInstanceTypeA.GenericArguments.Count;
                if (count != genericInstanceTypeB.GenericArguments.Count)
                {
                    return false;
                }

                for (var i = 0; i < count; i++)
                {
                    if (!AreTypeReferencesEqual(genericInstanceTypeA.GenericArguments[i], genericInstanceTypeB.GenericArguments[i]))
                    {
                        return false;
                    }
                }

                return true;
            }

            var typeDefinitionA = left.Resolve();
            var typeDefinitionB = right.Resolve();
            
            return typeDefinitionA != null && typeDefinitionB != null && typeDefinitionA.FullName == typeDefinitionB.FullName;
        }

        public static bool IsStruct(this TypeReference typeReference)
        {
            return typeReference != null && typeReference.IsValueType && !typeReference.IsEnum() && !typeReference.IsPrimitiveType();
        }

        public static bool IsEnum(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Enum);
        }
        
        public static bool IsByte(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Byte);
        }
        
        public static bool IsSByte(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.SByte);
        }
        
        public static bool IsInt(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Int32);
        }
        
        public static bool IsUInt(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.UInt32);
        }
        
        public static bool IsShort(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Int16);
        }
        
        public static bool IsUShort(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.UInt16);
        }
        
        public static bool IsLong(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Int64);
        }
        
        public static bool IsULong(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.UInt64);
        }
        
        public static bool IsFloat(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Float);
        }
        
        public static bool IsDouble(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Double);
        }
        
        public static bool IsDecimal(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Decimal);
        }
        
        public static bool IsChar(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Char);
        }
        
        public static bool IsBool(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.Boolean);
        }
        
        public static bool IsString(this TypeReference typeReference)
        {
            return typeReference.IsPrimitiveType(PrimitiveType.String);
        }

        private static bool IsPrimitiveType(this TypeReference typeReference, PrimitiveType type)
        {
            if (typeReference != null && primitiveTypes.TryGetValue(type, out var primitiveType))
            {
                return typeReference.FullName == primitiveType;
            }

            return false;
        }
        
        private static bool IsPrimitiveType(this TypeReference typeReference)
        {
            if (typeReference != null)
            {
                var fullName = typeReference.FullName;
                foreach (var primitiveType in primitiveTypes.Values)
                {
                    if (fullName == primitiveType)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        
        public static MethodDefinition FindCtor(this TypeDefinition typeDefinition)
        {
            return typeDefinition.FindMethod(".ctor");
        }
        
        public static MethodDefinition FindCCtor(this TypeDefinition typeDefinition)
        {
            return typeDefinition.FindMethod(".cctor");
        }
        
        public static MethodDefinition FindMethod(this TypeDefinition typeDefinition, string name)
        {
            if (typeDefinition != null)
            {
                return typeDefinition.Methods.FirstOrDefault(methodDefinition => methodDefinition.Name == name);
            }
            
            return null;
        }

        public static MethodDefinition FindMethodInParent(this TypeDefinition typeDefinition, string name, out TypeDefinition findTypeDefinition)
        {
            var curr = typeDefinition;
            while (curr != null)
            {
                var methodDefinition = curr.Methods.FirstOrDefault(methodDefinition => methodDefinition.Name == name);
                if (methodDefinition != null)
                {
                    findTypeDefinition = curr;
                    return methodDefinition;
                }

                var typeReference = curr.BaseType;
                if (typeReference != null)
                {
                    curr = typeReference.Resolve();
                }
                else
                {
                    break;
                }
            }

            findTypeDefinition = null;
            return null;
        }
        
        public static FieldDefinition FindField(this TypeDefinition typeDefinition, string name)
        {
            if (typeDefinition != null)
            {
                return typeDefinition.Fields.FirstOrDefault(fieldDefinition => fieldDefinition.Name == name);
            }
            
            return null;
        }

        public static FieldDefinition FindFieldInParent(this TypeDefinition typeDefinition, string name, out TypeDefinition findTypeDefinition)
        {
            var curr = typeDefinition;
            while (curr != null)
            {
                var fieldDefinition = curr.Fields.FirstOrDefault(fieldDefinition => fieldDefinition.Name == name);
                if (fieldDefinition != null)
                {
                    findTypeDefinition = curr;
                    return fieldDefinition;
                }

                var typeReference = curr.BaseType;
                if (typeReference != null)
                {
                    curr = typeReference.Resolve();
                }
                else
                {
                    break;
                }
            }

            findTypeDefinition = null;
            return null;
        }

        public static PropertyDefinition FindProperty(this TypeDefinition typeDefinition, string name)
        {
            if (typeDefinition != null)
            {
                return typeDefinition.Properties.FirstOrDefault(propertyDefinition => propertyDefinition.Name == name);
            }
            
            return null;
        }

        public static PropertyDefinition FindPropertyInParent(this TypeDefinition typeDefinition, string name, out TypeDefinition findTypeDefinition)
        {
            var curr = typeDefinition;
            while (curr != null)
            {
                var propertyDefinition = curr.Properties.FirstOrDefault(propertyDefinition => propertyDefinition.Name == name);
                if (propertyDefinition != null)
                {
                    findTypeDefinition = curr;
                    return propertyDefinition;
                }

                var typeReference = curr.BaseType;
                if (typeReference != null)
                {
                    curr = typeReference.Resolve();
                }
                else
                {
                    break;
                }
            }

            findTypeDefinition = null;
            return null;
        }

        public static CustomAttribute FindCustomAttribute(this TypeDefinition typeDefinition, string name)
        {
            if (typeDefinition != null && typeDefinition.HasCustomAttributes)
            {
                return typeDefinition.CustomAttributes.FirstOrDefault(customAttribute => customAttribute.AttributeType.Name == name);
            }

            return null;
        }
        
        public static AccessLevel GetAccessLevel(this TypeDefinition self)
        {
            var visibility = self.Attributes & TypeAttributes.VisibilityMask;
            if (self.IsNested)
            {
                switch (visibility)
                {
                    case TypeAttributes.NestedPublic:
                        return AccessLevel.Public;
                    case TypeAttributes.NestedPrivate:
                        return AccessLevel.Private;
                    case TypeAttributes.NestedFamily:
                        return AccessLevel.Protected;
                    case TypeAttributes.NestedAssembly:
                        return AccessLevel.Internal;
                    default:
                        return AccessLevel.Private;
                }
            }

            return visibility == TypeAttributes.Public ? AccessLevel.Public : AccessLevel.Internal;
        }
        
        public static AccessLevel GetAccessLevel(this FieldDefinition self)
        {
            var visibility = self.Attributes & FieldAttributes.FieldAccessMask;
            switch (visibility)
            {
                case FieldAttributes.Public:
                    return AccessLevel.Public;
                case FieldAttributes.Family:
                    return AccessLevel.Protected;
                case FieldAttributes.Assembly:
                    return AccessLevel.Internal;
                default:
                    return AccessLevel.Private;
            }
        }
        
        public static AccessLevel GetAccessLevel(this MethodDefinition self)
        {
            var visibility = self.Attributes & MethodAttributes.MemberAccessMask;
            switch (visibility)
            {
                case MethodAttributes.Public:
                    return AccessLevel.Public;
                case MethodAttributes.Family:
                    return AccessLevel.Protected;
                case MethodAttributes.Assembly:
                    return AccessLevel.Internal;
                default:
                    return AccessLevel.Private;
            }
        }

        public static bool CanAccess(this TypeDefinition self, TypeDefinition typeDefinition)
        {
            var accessLevel = typeDefinition.GetAccessLevel();
            switch (accessLevel)
            {
                case AccessLevel.Public:
                    return true;
                case AccessLevel.Internal:
                    return self.Module.Assembly == typeDefinition.Module.Assembly;
                case AccessLevel.Protected:
                    return self.Is(typeDefinition);
                case AccessLevel.Private:
                    return self == typeDefinition || self.IsNestedWithin(typeDefinition);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        // 判断嵌套关系
        public static bool IsNestedWithin(this TypeDefinition self, TypeDefinition typeDefinition)
        {
            var current = self.DeclaringType;
            while (current != null)
            {
                if (current == typeDefinition)
                {
                    return true;
                }
                
                current = current.DeclaringType;
            }
            
            return false;
        }
    }
}