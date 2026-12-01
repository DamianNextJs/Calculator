

using Calculator;

Console.WriteLine("Please enter the first number:");
double firstNumber = double.Parse(Console.ReadLine());
Console.WriteLine("Please enter the second number:");
double secondNumber = double.Parse(Console.ReadLine());

Console.WriteLine("""
    1) Add
    2) Subtract
    3) Multiply
    4) Divide
    5) Pow
    6) Sqrt
    7) Exit
    """);

int userChoice = int.Parse(Console.ReadLine());

double result = 0;

switch(userChoice)
{
    case 3:
        result = Calculator.Calculator.Multiply((int)firstNumber, (int)secondNumber);
        break;
    case 4:
        result = Calculator.Calculator.Divide((int)firstNumber, (int)secondNumber);
        break;
    case 7:
        Environment.Exit(67);
        break;

    default:
        result = 0;
        break;
}

Console.WriteLine("Result: ", result);