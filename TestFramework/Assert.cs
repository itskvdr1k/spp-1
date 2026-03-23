using System;

namespace TestFramework
{
    public static class Assert
    {
        public static void AreEqual(object expected, object actual)
        {
            if (!expected.Equals(actual))
                throw new AssertException($"Expected {expected} but got {actual}");
        }   

        public static void AreNotEqual(object a, object b)
        {
            if (a.Equals(b))
                throw new AssertException("Values should not be equal");
        }

        public static void IsTrue(bool condition)
        {
            if (!condition)
                throw new AssertException("Condition is false");
        }

        public static void IsFalse(bool condition)
        {
            if (condition)
                throw new AssertException("Condition is true");
        }

        public static void IsNull(object obj)
        {
            if (obj != null)
                throw new AssertException("Object is not null");
        }

        public static void IsNotNull(object obj)
        {
            if (obj == null)
                throw new AssertException("Object is null");
        }

        public static void Greater(int a, int b)
        {
            if (a <= b)
                throw new AssertException("First value must be greater");
        }

        public static void Less(int a, int b)
        {
            if (a >= b)
                throw new AssertException("First value must be less");
        }

        public static void Contains(string text, string value)
        {
            if (!text.Contains(value))
                throw new AssertException("String not contains value");
        }

        public static void Throws<T>(Action action)
            where T : Exception
        {
            try
            {
                action();
            }
            catch (T)
            {
                return;
            }

            throw new AssertException("Exception not thrown");
        }
    }
}