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

double result;

switch(userChoice)
{
    case 5:
        result = Calculator.Calculator.square(firstNumber, (int) secondNumber);
        break;

    case 6:
        result = Calculator.Calculator.Root(firstNumber);
        break;
}
