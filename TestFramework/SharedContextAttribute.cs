using System;

namespace TestFramework
{

    [AttributeUsage(AttributeTargets.Class)]
    public class SharedContextAttribute : Attribute
    {
        public string Name { get; }

        public SharedContextAttribute(string name)
        {
            Name = name;
        }
    }
}