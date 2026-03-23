using System.Threading;
using System.Threading.Tasks;

namespace TestedProject
{
    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Divide(int a, int b)
        {
            return a / b;
        }

        public async Task<int> AddAsync(int a, int b)
        {
            await Task.Delay(100);
            return a + b;
        }

        public string Hello(string name)
        {
            return "Hello " + name;
        }

        public void SlowOperation()
        {
            Thread.Sleep(2000);
        }

        public void VerySlowOperation()
        {
            Thread.Sleep(5000);
        }
    }
}