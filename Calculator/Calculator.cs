using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator;

public class Calculator
{
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Sub(int a, int b) 
    {
        return a - b;
    }
        

   public static int Multiply(int a, int b)
   {
       return a * b;
   }

    public static int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new Exception("Cannot divide by 0");
        }

        return a / b;
    }

    public static double Square(double num, int square)
    {
        return Math.Pow(num, square);
    }

    public static double Root(double num)
    {
        return Math.Sqrt(num);
    }
}
