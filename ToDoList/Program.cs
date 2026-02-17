// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello!");
Console.WriteLine("[S]ee all TODOs");
Console.WriteLine("[A]dd a TODO");
Console.WriteLine("[R]emove a TODO");
Console.WriteLine("[E]xit");


string userInput = Console.ReadLine() ?? "";

Console.WriteLine("User input: " + userInput );

int numberinput = int.Parse(Console.ReadLine() ?? "0");
Console.WriteLine(numberinput);
Console.ReadKey();


