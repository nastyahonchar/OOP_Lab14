using System;
using System.Collections.Generic;
using System.Linq;

class ReverserAndFilter
{
    private Predicate<int> filter;

    public void SetFilter(int n)
    {
        filter = x => x % n != 0;
    }

    public List<int> ExcludeDivisibleBy(IEnumerable<int> nums)
    {
        return nums.Reverse().Where(x => filter(x)).ToList();
    }
}

class Program
{
    static void Main()
    {
        var nums = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse);

        int divisor = int.Parse(Console.ReadLine()!);

        ReverserAndFilter filter = new ReverserAndFilter();
        filter.SetFilter(divisor);
        var result = filter.ExcludeDivisibleBy(nums);

        Console.WriteLine(string.Join(" ", result));
    }
}
