using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator
{
    internal  class MyMath : ICalculator
    {
        char[] _operators = { '+', '-', 'X', '\\', '%' };
        double ICalculator.Add(double value, double value2)
        {
            return value + value2;
        }

        double ICalculator.Divide(double value, double value2)
        {
            if (value2 == 0) throw new DivideByZeroException();
            return value / value2;
        }
        

        double ICalculator.Multiply(double value, double value2)
        {     
            return (value * value2);
        }

        double ICalculator.Subtract(double value, double value2)
        {
            return value - value2;  
        }
        // Input: userString. Output: two numbers and an operator
        double ICalculator.TokenizeString(string userInput, out double num2, out char _operator)
        {            
            StringBuilder stringBuilder = new StringBuilder();
            double num1 = 0;
                   num2 = 0;
             _operator = '0';

            for(int i = userInput.Length - 2; i >= 0; i--)
            {
                // if operator found
                if (_operators.Contains(userInput[i]))
                {                    
                        _operator = userInput[i];
                        num1 = double.Parse(stringBuilder.ToString());
                        stringBuilder.Clear();                       
                        continue;
                    
                }
                stringBuilder.Insert(0,userInput[i]);
            } 
                num2 = double.Parse(stringBuilder.ToString()); // Before exiting, extract last number
            return num1;
        }
    }
}
