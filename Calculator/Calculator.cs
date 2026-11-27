using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator;

public class Calculator
{
   public static int Multiply(int a, int b)
   {
       return a * b;
   }

    public static int Divide(int a, int b)
    {
        if(b == 0)
        {
            throw new Exception("Cannot divide by 0");
        }

        return a / b;
    }

}
