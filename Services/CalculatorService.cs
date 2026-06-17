using Calulator.Services;
using System;

namespace Calulator.Services
{
    public class CalculatorService : ICalculatorService
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new ArgumentException("Cannot divide by zero");

            return a / b;
        }

        public double ProcessCalculator(double num1, double num2,Func<double, double, double> op)
        {
            return op(num1, num2);
        }
    }
}