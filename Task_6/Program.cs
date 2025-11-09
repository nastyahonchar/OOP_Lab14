using System;
using System.Collections.Generic;
using System.Linq;

class ReverserAndFilter
{
    public List<int> ExcludeDivisibleBy(IEnumerable<int> nums, int n)
    {
        Predicate<int> filter = x => x % n != 0;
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
        var result = filter.ExcludeDivisibleBy(nums, divisor);

        Console.WriteLine(string.Join(" ", result));
    }
}
