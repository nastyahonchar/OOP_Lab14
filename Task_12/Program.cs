using System;
using System.Collections.Generic;
using System.Linq;

class InfernoIII
{
    private List<int> gems;
    private List<(string Type, int Parameter, Predicate<int> Filter)> activeFilters;

    public InfernoIII(List<int> initialGems)
    {
        gems = initialGems;
        activeFilters = new List<(string, int, Predicate<int>)>();
    }

    private Predicate<int> GetPredicate(string filterType, int parameter)
    {
        return index =>
        {
            int left = index == 0 ? 0 : gems[index - 1];
            int right = index == gems.Count - 1 ? 0 : gems[index + 1];
            int current = gems[index];

            switch (filterType)
            {
                case "Sum Left":
                    return left + current == parameter;

                case "Sum Right":
                    return current + right == parameter;

                case "Sum Left Right":
                    return left + current + right == parameter;

                default:
                    return false;
            }
        };
    }

    public void AddFilter(string type, int parameter)
    {
        var filter = GetPredicate(type, parameter);
        activeFilters.Add((type, parameter, filter));
    }

    public void RemoveFilter(string type, int parameter)
    {
        activeFilters.RemoveAll(f => f.Type == type && f.Parameter == parameter);
    }

    public void ExecuteCommand(string input)
    {
        var info = input.Split(';', StringSplitOptions.RemoveEmptyEntries);
        string command = info[0];
        string filterType = info[1];
        int parameter = int.Parse(info[2]);

        switch (command)
        {
            case "Exclude":
                AddFilter(filterType, parameter);
                break;
            case "Reverse":
                RemoveFilter(filterType, parameter);
                break;
            default:
                throw new ArgumentException("Invalid command");
        }
    }

    public void Forge()
    {
        var excluded = new List<int>();

        foreach (var f in activeFilters)
        {
            for (int i = 0; i < gems.Count; i++)
            {
                if (f.Filter(i))
                    excluded.Add(i);
            }
        }

        var result = gems.Where((g, i) => !excluded.Contains(i));
        Console.WriteLine(string.Join(" ", result));
    }
}

class Program
{
    static void Main()
    {
        List<int> initialGems = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

        var inferno = new InfernoIII(initialGems);

        string input;
        while ((input = Console.ReadLine()!.Trim()) != "Forge")
        {
            inferno.ExecuteCommand(input);
        }

        inferno.Forge();
    }
}
