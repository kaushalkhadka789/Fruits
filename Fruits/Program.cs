using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        // Step 1: Create a List<string> with 3 favorite fruits
        List<string> fruits = new List<string>() { "Mango", "Apple", "Banana" };

        Console.WriteLine("=== Initial List of Fruits ===");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Console.WriteLine();

        // Step 2: Add a new fruit to the list
        fruits.Add("Orange");
        Console.WriteLine("After Adding 'Orange':");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Console.WriteLine();

        // Step 3: Remove one fruit from the list
        fruits.Remove("Apple");
        Console.WriteLine("After Removing 'Apple':");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Console.WriteLine();

        // Create a Dictionary<int
        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>()
        {
            { 1, "Mango" },
            { 2, "Banana" },
            { 3, "Orange" }
        };

        //  Add a new entry to the dictionary
        fruitDictionary.Add(4, "Pineapple");

        // Print all key-value pairs
        Console.WriteLine("=== Fruit Dictionary ===");
        foreach (KeyValuePair<int, string> entry in fruitDictionary)
        {
            Console.WriteLine($"ID: {entry.Key}, Name: {entry.Value}");
        }
    }
}
