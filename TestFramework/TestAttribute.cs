using System;

namespace TestFramework
{
    [AttributeUsage(AttributeTargets.Method)]
    public class TestAttribute : Attribute
    {
        public string Description { get; set; }

        public TestAttribute()
        {
        }

        public TestAttribute(string description)
        {
            Description = description;
        }
    }
}