using System;
using System.Linq;

class NameFilter
{
    private Predicate<string> isValidLength;

    public NameFilter(int maxLength)
    {
        isValidLength = name => name.Length <= maxLength;
    }

    public void PrintValidNames(string[] names)
    {
        names.Where(name => isValidLength(name)).ToList().ForEach(Console.WriteLine);
    }
}

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine()!);
        string[] names = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        NameFilter filter = new NameFilter(n);
        filter.PrintValidNames(names);
    }
}
