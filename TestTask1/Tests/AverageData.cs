using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTask1.Tests
{
    public class AverageData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { new double[] { 1, 2, 3 }, 2 };
            yield return new object[] { new double[] { 5, 5, 5 }, 5 };
            yield return new object[] { new double[] { 10, 20, 30 }, 20 };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
