using TestFramework;
using Tests;

namespace TestRunner
{
    class Program
    {
        static void Main(string[] args)
        {
            var executor = new TestExecutor();

            ParallelConfig.MaxDegreeOfParallelism = 2;

            executor.RunSequential(typeof(CalculatorParallelTests).Assembly);

            System.Console.WriteLine();

            executor.RunTests(typeof(CalculatorParallelTests).Assembly);

            System.Console.ReadLine();
        }
    }
}