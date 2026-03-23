using System.Threading.Tasks;
using TestFramework;
using TestedProject;

namespace Tests
{
    [TestClass]
    public class CalculatorParallelTests
    {
        private Calculator calc;

        [Setup]
        public void Init()
        {
            calc = new Calculator();
        }

        [Cleanup]
        public void Clear()
        {
            calc = null;
        }

        [Test]
        public void AddTest1()
        {
            Assert.AreEqual(4, calc.Add(2, 2));
        }

        [Test]
        public void AddTest2()
        {
            Assert.AreEqual(10, calc.Add(5, 5));
        }

        [Test]
        public async Task AsyncTest()
        {
            var result = await calc.AddAsync(3, 3);
            Assert.AreEqual(6, result);
        }

        [Test]
        public void SlowTest()
        {
            calc.SlowOperation();
            Assert.IsTrue(true);
        }

        [Test]
        [Timeout(1000)]
        public void TimeoutTest()
        {
            calc.VerySlowOperation();
        }

        [Test]
        public void DivideByZeroTest()
        {
            Assert.Throws<System.DivideByZeroException>(() => calc.Divide(5, 0));
        }

        /*[Test]
        public void SlowTest1()
        {
            calc.SlowOperation();
        }

        [Test]
        public void SlowTest2()
        {
            calc.SlowOperation();
        }

        [Test]
        public void SlowTest3()
        {
            calc.SlowOperation();
        }

        [Test]
        public void SlowTest4()
        {
            calc.SlowOperation();
        }*/
    }
}