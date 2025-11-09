using System;
using System.Collections.Generic;
using System.Linq;

class DivisibleFinder
{
    private List<int> divisors;
    private Predicate<int> isDivisible;

    public DivisibleFinder(List<int> divisors)
    {
        this.divisors = divisors;
        isDivisible = num => this.divisors.All(d => d != 0 && num % d == 0);
    }

    public List<int> FindNumbers(int n)
    {
        return Enumerable.Range(1, n).Where(num => isDivisible(num)).ToList();
    }
}

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine()!);
        var divisors = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

        DivisibleFinder finder = new DivisibleFinder(divisors);
        var result = finder.FindNumbers(n);

        Console.WriteLine(string.Join(" ", result));
    }
}
