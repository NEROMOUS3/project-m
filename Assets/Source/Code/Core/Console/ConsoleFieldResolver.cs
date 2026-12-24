using System;
using System.Collections.Generic;
using System.Reflection;
using Source.Code.Core.Attributes;
using Source.Code.Core.Components;
using UnityEngine;

namespace Source.Code.Core.Console
{
    public class ConsoleFieldResolver
    {
        public bool TrySetField(GameEntity entity, string fieldName, string value)
        {
            var type = entity.GetType();
            var fields = GetAllFields(type);
            foreach (FieldInfo field in fields)
            {
                ConsoleFieldAttribute attribute =
                    field.GetCustomAttribute<ConsoleFieldAttribute>();

                if (attribute == null)
                    continue;

                Debug.Log(attribute.Name);
                if (string.Equals(fieldName, attribute.Name, StringComparison.OrdinalIgnoreCase))
                {
                    return SetFieldValue(field, value, entity);
                }
            }

            return false;

        }

        private bool SetFieldValue(FieldInfo field, string value, object instance)
        {
            try
            {
                Type fieldType = field.FieldType;

                object convertedValue = Convert.ChangeType(
                    value,
                    fieldType
                );

                field.SetValue(instance, convertedValue);

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to set field '{field.Name}': {exception.Message}");
                return false;
            }
        }
        
        private static IEnumerable<FieldInfo> GetAllFields(Type type)
        {
            while (type != null && type != typeof(object))
            {
                FieldInfo[] fields = type.GetFields(
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly
                );

                foreach (FieldInfo field in fields)
                    yield return field;

                type = type.BaseType;
            }
        }
    }
}
