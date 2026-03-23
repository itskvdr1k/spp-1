using System;

namespace TestFramework
{
    public static class SafeConsole
    {
        private static readonly object _lock = new object();

        public static void WriteLine(string message)
        {
            lock (_lock)
            {
                Console.WriteLine(message);
            }
        }
    }
}