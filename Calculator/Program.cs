using Calculator;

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

double firstNumber;
double secondNumber;

Console.WriteLine("Please enter the first number:");
firstNumber = double.Parse(Console.ReadLine());

double result = 0;

switch (userChoice)
{
    case 1:
        secondNumber = secondNumberPrompt();
        result = Calculator.Calculator.Add(firstNumber, secondNumber);
        break;
    case 2:
        secondNumber = secondNumberPrompt();
        result = Calculator.Calculator.Sub(firstNumber, secondNumber);
        break;
    case 3:
        secondNumber = secondNumberPrompt();
        result = Calculator.Calculator.Multiply(firstNumber, secondNumber);
        break;
    case 4:
        secondNumber = secondNumberPrompt();
        result = Calculator.Calculator.Divide(firstNumber, secondNumber);
        break;
    case 5:
        result = Calculator.Calculator.Square(firstNumber);
        break;
    case 6:
        result = Calculator.Calculator.Root(firstNumber);
        break;
    case 7:
        Environment.Exit(67);
        break;
    default:
        result = 0;
        break;
} 


Console.WriteLine($"Result: {result}");

double secondNumberPrompt()
{
    Console.WriteLine("Please enter the second number:");
    return double.Parse(Console.ReadLine());
}