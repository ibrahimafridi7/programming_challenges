using System;

class HelloWorld 
{
    static void Main() 
    {
        Console.WriteLine("Hello World from C#!");
        
        // Basic variables
        int age = 25;
        string name = "Developer";
        double salary = 50000.50;
        
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Salary: ${salary}");
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}