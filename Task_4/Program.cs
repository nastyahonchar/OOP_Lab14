using System;
using System.Collections.Generic;
using System.Linq;

class RangeFilter
{
    private Predicate<int> filter;

    public void SetFilter(string type)
    {
        if (type == "even")
            filter = n => n % 2 == 0;
        else
            filter = n => n % 2 != 0;
    }

    public List<int> GetFilteredRange(int start, int end)
    {
        return Enumerable.Range(start, end - start + 1).Where(n => filter(n)).ToList();
    }
}

class Program
{
    static void Main()
    {
        int[] range = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

        string command = Console.ReadLine()!;

        RangeFilter f = new RangeFilter();
        f.SetFilter(command);

        var result = f.GetFilteredRange(range[0], range[1]);
        Console.WriteLine(string.Join(" ", result));
    }
}
