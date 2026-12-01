using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator;

public class Calculator
{
    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Sub(double a, double b) 
    {
        var result = a - b;
        return result;
    }
        

   public static double Multiply(double a, double b)
   {
       return a * b;
   }

    public static double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new Exception("Cannot divide by 0");
        }

        return a / b;
    }

    public static double Square(double num, double square)
    {
        return Math.Pow(num, square);
    }

    public static double Root(double num)
    {
        return Math.Sqrt(num);
    }
}
