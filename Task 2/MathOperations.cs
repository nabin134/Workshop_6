using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Task_2
{
    internal class MathOperations
    {
        public delegate int Calculate(int a, int b);

        public class MathOperation
        {
            public static int Add(int a, int b) => a + b;
            public static int Subtract(int a, int b) => a - b;
        }

        // Forward the top-level methods to the working implementations
        internal static int Add(int a, int b) => MathOperation.Add(a, b);

        internal static int Subtract(int a, int b) => MathOperation.Subtract(a, b);
    }
}
