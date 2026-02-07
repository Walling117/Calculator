using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator
{
    internal interface ICalculator
    {
         double Add(double value, double value2);
        double Subtract(double value, double value2);
        double Multiply(double value, double value2);
        double Divide(double value, double value2);


        double TokenizeString(string userInput, out double num2, out char _operator);
    }
}
