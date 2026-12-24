using System;

namespace Source.Code.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ConsoleFieldAttribute: Attribute
    {
        public string Name { get; }

        public ConsoleFieldAttribute(string name)
        {
            Name = name;
        }
    }
}
