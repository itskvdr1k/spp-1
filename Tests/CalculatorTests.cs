using System.Threading.Tasks;
using TestFramework;
using TestedProject;

namespace Tests
{
    [TestClass("Calculator Tests")]
    public class CalculatorTests
    {
        Calculator calc;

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
        public void AddTest()
        {
            Assert.AreEqual(8, calc.Add(2, 2));
        }

        [Test]
        public void NotEqualTest()
        {
            Assert.AreNotEqual(5, calc.Add(2, 2));
        }

        [Test]
        public void TrueTest()
        {
            Assert.IsTrue(calc.Add(1, 1) == 2);
        }

        [Test]
        public void FalseTest()
        {
            Assert.IsFalse(calc.Add(1, 1) == 3);
        }

        [Test]
        public void NullTest()
        {
            Assert.IsNull(null);
        }

        [Test]
        public void NotNullTest()
        {
            Assert.IsNotNull(calc);
        }

        [Test]
        public void GreaterTest()
        {
            Assert.Greater(calc.Add(2, 2), 3);
        }

        [Test]
        public void LessTest()
        {
            Assert.Less(calc.Add(2, 2), 5);
        }

        [Test]
        public void ContainsTest()
        {
            Assert.Contains(calc.Hello("Ivan"), "Ivan");
        }

        [Test]
        public void ExceptionTest()
        {
            Assert.Throws<System.DivideByZeroException>(() => calc.Divide(5, 0));
        }

        [Test]
        public async Task AsyncTest()
        {
            var result = await calc.AddAsync(5, 5);

            Assert.AreEqual(10, result);
        }
    }
}