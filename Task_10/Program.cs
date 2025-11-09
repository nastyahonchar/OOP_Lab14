using System;
using System.Collections.Generic;
using System.Linq;

class PartyManager
{
    private List<string> guests;

    public PartyManager(List<string> initialGuests)
    {
        guests = initialGuests;
    }

    private Predicate<string> GetPredicate(string criteria, string value)
    {
        Predicate<string> filter;

        switch (criteria)
        {
            case "StartsWith":
                filter = name => name.StartsWith(value);
                break;
            case "EndsWith":
                filter = name => name.EndsWith(value);
                break;
            case "Length":
                int length = int.Parse(value);
                filter = name => name.Length == length;
                break;
            default:
                throw new ArgumentException("Invalid criteria");
        }

        return filter;
    }

    public void ExecuteCommand(string input)
    {
        var info = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string action = info[0];
        string criteria = info[1];
        string value = info[2];

        Predicate<string> filter = GetPredicate(criteria, value);

        switch (action)
        {
            case "Remove":
                guests.RemoveAll(filter);
                break;
            case "Double":
                var toAdd = guests.Where(g => filter(g)).ToList();
                guests.AddRange(toAdd);
                break;
            default:
                throw new ArgumentException("Invalid action");
        }
    }

    public void PrintGuests()
    {
        if (guests.Count == 0)
            Console.WriteLine("Nobody is going to the party!");
        else
            Console.WriteLine($"{string.Join(", ", guests)} are going to the party!");
    }
}

class Program
{
    static void Main()
    {
        List<string> initialGuests = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

        PartyManager party = new PartyManager(initialGuests);

        string input;
        while ((input = Console.ReadLine()!) != "Party!")
        {
            party.ExecuteCommand(input);
        }

        party.PrintGuests();
    }
}
