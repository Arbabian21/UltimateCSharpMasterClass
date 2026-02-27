// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices.Marshalling;

Console.WriteLine("Hello!");
List<string> ToDoList = new List<string>();

Console.WriteLine("What do you want to do?");

bool isOver = false;
do
{
    Console.WriteLine("\n[S]ee all TODOs");
    Console.WriteLine("[A]dd a TODO");
    Console.WriteLine("[R]emove a TODO");
    Console.WriteLine("[E]xit");

    var input = Console.ReadLine();
    switch (input)
    {
        case "S":
        case "s":
            Console.WriteLine("See all ToDo's");
            seeTodos();
            break;
        case "A":
        case "a":
            Console.WriteLine("Add a ToDo");
            addTodo();
            break;
        case "R":
        case "r":
            Console.WriteLine("Remove a ToDo");
            removeTodo();
            break;
        case "E":
        case "e":
            Console.WriteLine("Exiting..");
            isOver = true;
            break;
        default:
            Console.WriteLine("Invalid Input");
            break;
    }
} while (!isOver);


void seeTodos()
{
    if (ToDoList.Count == 0)
    {
        Console.WriteLine("No TODOs have been added yet");
        return;
    }


    for (int i = 0; i < ToDoList.Count; i++)
        Console.WriteLine($"{i + 1}. {ToDoList[i]}");
}

void addTodo()
{
    string description;
    bool isValidAnswer = false;
    do
    {
        Console.WriteLine("Enter the TODO description:");
        description = Console.ReadLine();


    } while (!isDescripitonValid(description));
    ToDoList.Add(description);
}

bool isDescripitonValid(string description)
{
    if (description == "")
    {
        Console.WriteLine("The description cannot be empty.");
        return false;
    }
    if (ToDoList.Contains(description))
    {
        Console.WriteLine("The description must be unique.");
        return false;
    }
    return true;

}

void removeTodo()
{
    if (ToDoList.Count == 0)
    {
        Console.WriteLine("No TODOs have been added yet.");
        return;
    }
    int index;
    bool isValidIndex = false;
    do
    {
        Console.WriteLine("Select the index of the TODO you want to remove:");
        seeTodos();

    } while (!TryReadIndex(out index));
    RemoveToDoAtIndex(index);
}

void RemoveToDoAtIndex(int index)
{
    var toRemove = ToDoList[index - 1];
    ToDoList.RemoveAt(index - 1);
    Console.WriteLine($"TODO removed: {toRemove}");
}

bool TryReadIndex(out int index)
{
    var userInput = Console.ReadLine();
    if (userInput == "")
    {
        index = 0;
        Console.WriteLine("Selected index cannot be empty.");
        return false;
    }
    if (int.TryParse(userInput, out index) && 1 <= index && index <= ToDoList.Count)
        return true;
    Console.WriteLine("The given index is not valid.");
    return false;
}