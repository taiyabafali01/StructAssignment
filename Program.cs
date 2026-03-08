using System;

// Define a struct called Number
// A struct is a value type used to store small amounts of related data
public struct Number
{
    // Property called Amount of type decimal
    public decimal Amount { get; set; }
}

class Program
{
    static void Main()
    {
        // Create an object of the Number struct
        Number numberObject = new Number();

        // Assign a value to the Amount property
        numberObject.Amount = 100.50m;

        // Print the value to the console
        Console.WriteLine("The amount is: " + numberObject.Amount);

        // Keep the console window open
        Console.ReadKey();
    }
}