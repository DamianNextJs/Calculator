using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator;

public class Calculator
{
    public static double Square(double num, int square)
    {
        return Math.Pow(num, square);
    }

    public static double Root(double num)
    {
        return Math.Sqrt(num);
    }
}
