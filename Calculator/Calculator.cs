using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator;

public class Calculator
{
    public static double square(double num, int square)
    {
        return Math.Pow(num, square);
    }

    public static double root(double num)
    {
        return Math.Sqrt(num);
    }
}
