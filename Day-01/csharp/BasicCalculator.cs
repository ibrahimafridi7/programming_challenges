using System;

class BasicCalculator 
{
    static void Main() 
    {
        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());
        
        Console.Write("Enter operation (+, -, *, /): ");
        char operation = Console.ReadLine()[0];
        
        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());
        
        double result = 0;
        bool validOperation = true;
        
        switch(operation) 
        {
            case '+':
                result = num1 + num2;
                break;
            case '-':
                result = num1 - num2;
                break;
            case '*':
                result = num1 * num2;
                break;
            case '/':
                if(num2 != 0) {
                    result = num1 / num2;
                } else {
                    Console.WriteLine("Error: Division by zero!");
                    validOperation = false;
                }
                break;
            default:
                Console.WriteLine("Invalid operation!");
                validOperation = false;
                break;
        }
        
        if(validOperation) {
            Console.WriteLine($"Result: {num1} {operation} {num2} = {result}");
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}