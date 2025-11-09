using System;
using System.Linq;

class CustomSorter
{
    private Comparison<int> comparator;

    public CustomSorter()
    {
        comparator = (a, b) =>
        {
            if (a % 2 == 0 && b % 2 != 0)
                return -1;

            if (a % 2 != 0 && b % 2 == 0)
                return 1;
                
            return a.CompareTo(b);
        };
    }

    public void SortAndPrint(int[] numbers)
    {
        Array.Sort(numbers, comparator);
        Console.WriteLine(string.Join(" ", numbers));
    }
}

class Program
{
    static void Main()
    {
        int[] numbers = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

        CustomSorter sorter = new CustomSorter();
        sorter.SortAndPrint(numbers);
    }
}
