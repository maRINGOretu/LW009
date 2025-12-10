using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consoleTask1.Services
{
    public class MathService
    {
        public double Power(double x, double y)
        {
            return Math.Pow(x, y);
        }

        public double Sqrt(double x)
        {
            if (x < 0)
                throw new ArgumentOutOfRangeException(nameof(x), "Value must be >= 0");
            return Math.Sqrt(x);
        }

        public double Average(double[] numbers)
        {
            if (numbers is null)
                throw new ArgumentNullException(nameof(numbers));

            if (numbers.Length == 0)
                throw new ArgumentOutOfRangeException(nameof(numbers), "Array cannot be empty");

            return numbers.Average();
        }
    }
}
