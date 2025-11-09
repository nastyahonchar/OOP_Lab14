using System;
using System.Linq;

class MinFinder
{
    private Func<int[], int> findMin;

    public MinFinder()
    {
        findMin = numbers => numbers.Min();
    }

    public int GetMin(string input)
    {
        int[] numbers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        return findMin(numbers);
    }
}

class Program
{
    static void Main()
    {
        string input = Console.ReadLine()!;

        MinFinder finder = new MinFinder();
        Console.WriteLine(finder.GetMin(input));
    }
}
