using System;

namespace TestFramework
{
    [AttributeUsage(AttributeTargets.Class)]
    public class TestClassAttribute : Attribute
    {
        public string Name { get; set; }

        public TestClassAttribute()
        {
        }

        public TestClassAttribute(string name)
        {
            Name = name;
        }
    }
}