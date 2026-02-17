// See https://aka.ms/new-console-template for more information
using System.Diagnostics;

int number1 = 0, number2 = 0;

bool isValidInput = false;

Console.WriteLine("Hello!");
Console.WriteLine("Input the first number");

// first valid number
while (!isValidInput)
{

    string input = Console.ReadLine();

    if (int.TryParse(input, out int result))
    {
        number1 = result;
        isValidInput = true;
    }
    else
    {
        Console.WriteLine("You must enter a valid number");
    }
}

isValidInput  = false;
Console.WriteLine("Input the second number");

while (!isValidInput)
{

    string input = Console.ReadLine();

    if (int.TryParse(input, out int result))
    {
        number2 = result;
        isValidInput = true;
    }
    else
    {
        Console.WriteLine("You must enter a valid number");
    }
}
isValidInput = false;

Console.WriteLine("What do you want to do?");
Console.WriteLine("[A]dd numbers");
Console.WriteLine("[S]ubtract numbers");
Console.WriteLine("[M]ultiply numbers");

while (!isValidInput)
{

    string input = Console.ReadLine();
    input = input.ToLower();

    if (input.Length == 1 && (input == "s" || input == "m" || input == "a"))
    {
        calculate(number1, input, number2);   
        isValidInput = true;
    }
    else
    {
        Console.WriteLine("You must enter a valid key");
    }
}
isValidInput = false;

Console.WriteLine("Press any key to close.");
Console.ReadLine();




void calculate(int number1, string behavior, int number2)
{
    switch (behavior)
    {
        case "s":
            Console.WriteLine($"{number1} - {number2} = {number1 - number2}");
            break;
        case "a":
            Console.WriteLine($"{number1} + {number2} = {number1 + number2}");
            break;
        case "m":
            Console.WriteLine($"{number1} * {number2} = {number1 * number2}");
            break;

        default:
            Console.WriteLine("Could not process your request");
            break;
    }
}