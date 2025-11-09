using System;
using System.Linq;

class NamePrinter
{
    private Action<string> printAction;

    public NamePrinter()
    {
        printAction = name => Console.WriteLine(name);
    }

    public void PrintAll(string input)
    {
        var names = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Array.ForEach(names, printAction);
    }
}

class Program
{
    static void Main()
    {
        string input = Console.ReadLine()!;

        NamePrinter printer = new NamePrinter();
        printer.PrintAll(input);
    }
}
