using System;
using System.Collections.Generic;
using System.Linq;

class PartyReservationFilterModule
{
    private List<string> guests;
    private List<(string Type, string Parameter, Predicate<string> Filter)> activeFilters;

    public PartyReservationFilterModule(List<string> initialGuests)
    {
        guests = initialGuests;
        activeFilters = new List<(string, string, Predicate<string>)>();
    }

    private Predicate<string> GetPredicate(string filterType, string parameter)
    {
        switch (filterType)
        {
            case "Starts with":
                return name => name.StartsWith(parameter);
            case "Ends with":
                return name => name.EndsWith(parameter);
            case "Length":
                int length = int.Parse(parameter);
                return name => name.Length == length;
            case "Contains":
                return name => name.Contains(parameter);
            default:
                throw new ArgumentException("Invalid filter type");
        }
    }

    public void AddFilter(string filterType, string parameter)
    {
        Predicate<string> filter = GetPredicate(filterType, parameter);
        activeFilters.Add((filterType, parameter, filter));
    }

    public void RemoveFilter(string filterType, string parameter)
    {
        activeFilters.RemoveAll(f => f.Type == filterType && f.Parameter == parameter);
    }

    public void ExecuteCommand(string input)
    {
        var info = input.Split(';', StringSplitOptions.RemoveEmptyEntries);
        string command = info[0];
        string filterType = info[1];
        string parameter = info[2];

        switch (command)
        {
            case "Add filter":
                AddFilter(filterType, parameter);
                break;
            case "Remove filter":
                RemoveFilter(filterType, parameter);
                break;
            default:
                throw new ArgumentException("Invalid command");
        }
    }

    public void Print()
    {
        List<string> result = guests;

        foreach (var f in activeFilters)
        {
            result = result.Where(name => !f.Filter(name)).ToList();
        }

        Console.WriteLine(string.Join(" ", result));
    }
}

class Program
{
    static void Main()
    {
        List<string> initialGuests = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

        var prfm = new PartyReservationFilterModule(initialGuests);

        string input;
        while ((input = Console.ReadLine()!.Trim()) != "Print")
        {
            prfm.ExecuteCommand(input);
        }

        prfm.Print();
    }
}
