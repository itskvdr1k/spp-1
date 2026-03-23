using System;

namespace TestFramework
{
    public class AssertException : Exception
    {
        public AssertException(string message) : base(message)
        {
        }
    }
}