using consoleTask1.Services;
using TestTask1.Tests;

namespace Task1.Tests.Tests
{
    public class MathServiceTests
    {
        private readonly MathService _service = new();

        public static IEnumerable<object[]> SqrtData =>
            new List<object[]>
            {
                new object[] { 4, 2 },
                new object[] { 9, 3 },
                new object[] { 16, 4 }
            };

        [Fact]
        public void Power_ReturnsCorrectValue()
        {
            var result = _service.Power(2, 3);
            Assert.Equal(8, result);
        }

        [Theory]
        [InlineData(2, 2, 4)]
        [InlineData(3, 3, 27)]
        [InlineData(10, 1, 10)]
        public void Power_WorksWithDifferentValues(double x, double y, double expected)
        {
            var result = _service.Power(x, y);
            Assert.Equal(expected, result);
        }

        [Theory]
        [MemberData(nameof(SqrtData))]
        public void Sqrt_ReturnsExpected(double input, double expected)
        {
            var result = _service.Sqrt(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [ClassData(typeof(AverageData))]
        public void Average_ReturnsCorrect(double[] numbers, double expected)
        {
            var result = _service.Average(numbers);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Sqrt_Throws_WhenNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.Sqrt(-1));
        }

        [Fact]
        public void Average_Throws_WhenEmpty()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.Average(Array.Empty<double>()));
        }

        [Fact]
        public void Average_Throws_WhenNull()
        {
            Assert.Throws<ArgumentNullException>(() => _service.Average(null));
        }

        [Fact]
        public void SameReference_Test()
        {
            var s1 = _service;
            var s2 = _service;

            Assert.Same(s1, s2);
        }

        [Fact]
        public void Sqrt_ExceptionMessage_IsCorrect()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => _service.Sqrt(-10));
            Assert.Contains(">= 0", ex.Message);
        }

        [Fact]
        public void Average_InRange()
        {
            var result = _service.Average(new[] { 2.0, 4.0, 6.0 });
            Assert.InRange(result, 1, 10);
        }
    }
}
