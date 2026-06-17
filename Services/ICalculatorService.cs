using System;

namespace Calulator.Services
{
    public interface ICalculatorService
    {

        // public delegate double ProcessCalculatorDelegate(double num1, double num2);

        public double ProcessCalculator(double num1, double num2, Func<double, double, double> op);

        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
    }
}