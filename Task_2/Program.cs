using System;
using System.Linq;

class KnightsOfHonor
{
    private Action<string> honorAction;

    public KnightsOfHonor()
    {
        honorAction = name => Console.WriteLine($"Sir {name}");
    }

    public void HonorAll(string input)
    {
        var names = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Array.ForEach(names, honorAction);
    }
}

class Program
{
    static void Main()
    {
        string input = Console.ReadLine()!;

        KnightsOfHonor honorer = new KnightsOfHonor();
        honorer.HonorAll(input);
    }
}
