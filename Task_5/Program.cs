using System;
using System.Collections.Generic;
using System.Linq;

class ArithmeticProcessor
{
    private List<int> numbers;

    private Func<List<int>, List<int>> add = nums => nums.Select(n => n + 1).ToList();
    private Func<List<int>, List<int>> multiply = nums => nums.Select(n => n * 2).ToList();
    private Func<List<int>, List<int>> subtract = nums => nums.Select(n => n - 1).ToList();
    private Action<List<int>> print = nums => Console.WriteLine(string.Join(" ", nums));

    public ArithmeticProcessor(List<int> Numbers)
    {
        numbers = Numbers;
    }

    public void ProcessCommands()
    {
        string command;
        while ((command = Console.ReadLine()!.Trim()) != "end")
        {
            switch (command)
            {
                case "add":
                    numbers = add(numbers);
                    break;
                case "multiply":
                    numbers = multiply(numbers);
                    break;
                case "subtract":
                    numbers = subtract(numbers);
                    break;
                case "print":
                    print(numbers);
                    break;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        var numbers = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

        ArithmeticProcessor processor = new ArithmeticProcessor(numbers);
        processor.ProcessCommands();
    }
}
