using System;
using UnityEngine;

namespace Source.Code.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class ReadOnlyFieldAttribute: PropertyAttribute { }
}
