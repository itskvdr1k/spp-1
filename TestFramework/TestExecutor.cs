using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace TestFramework
{
    public class TestExecutor
    {
        public void RunTests(Assembly assembly)
        {
            var testMethods = assembly.GetTypes()
                .Where(t => t.GetCustomAttribute<TestClassAttribute>() != null)
                .SelectMany(t => t.GetMethods()
                    .Where(m => m.GetCustomAttribute<TestAttribute>() != null)
                    .Select(m => new { Class = t, Method = m }))
                .ToList();

            SafeConsole.WriteLine($"Total tests: {testMethods.Count}");

            var stopwatch = Stopwatch.StartNew();

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = ParallelConfig.MaxDegreeOfParallelism
            };

            Parallel.ForEach(testMethods, options, test =>
            {
                ExecuteTest(test.Class, test.Method);
            });

            stopwatch.Stop();

            SafeConsole.WriteLine($"Parallel execution time: {stopwatch.ElapsedMilliseconds} ms");
        }

        private void ExecuteTest(Type cls, MethodInfo method)
        {
            object instance = Activator.CreateInstance(cls);

            var setup = cls.GetMethods()
                .FirstOrDefault(m => m.GetCustomAttribute<SetupAttribute>() != null);

            var cleanup = cls.GetMethods()
                .FirstOrDefault(m => m.GetCustomAttribute<CleanupAttribute>() != null);

            var timeoutAttr = method.GetCustomAttribute<TimeoutAttribute>();

            try
            {
                setup?.Invoke(instance, null);

                if (timeoutAttr != null)
                {
                    RunWithTimeout(instance, method, timeoutAttr.Milliseconds);
                }
                else
                {
                    method.Invoke(instance, null);
                }

                cleanup?.Invoke(instance, null);

                SafeConsole.WriteLine($"PASSED: {method.Name}");
            }
            catch (Exception ex)
            {
                SafeConsole.WriteLine($"FAILED: {method.Name} -> {ex.InnerException?.Message}");
            }
        }

        private void RunWithTimeout(object instance, MethodInfo method, int timeout)
        {
            var task = Task.Run(() => method.Invoke(instance, null));

            if (!task.Wait(timeout))
            {
                throw new Exception($"Timeout {timeout} ms exceeded");
            }
        }

        public void RunSequential(Assembly assembly)
        {
            var tests = assembly.GetTypes()
                .Where(t => t.GetCustomAttribute<TestClassAttribute>() != null)
                .SelectMany(t => t.GetMethods()
                    .Where(m => m.GetCustomAttribute<TestAttribute>() != null)
                    .Select(m => new { Class = t, Method = m }))
                .ToList();

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            foreach (var test in tests)
            {
                ExecuteTest(test.Class, test.Method);
            }

            stopwatch.Stop();

            SafeConsole.WriteLine($"Sequential time: {stopwatch.ElapsedMilliseconds} ms");
        } 
    }
}