using System;

class Program
{
    record CalculationRecord(DateTime Timestamp, double Num1, string Operator, double Num2, double Result);
    static List<CalculationRecord> history = new();
    const int MAX_HISTORY = 1000; // Prevent unbounded memory growth
    const int MAX_INPUT_LENGTH = 100; // Prevent excessive input

    static void Main(string[] args)
    {
        Console.WriteLine("=== Simple Calculator (.NET 8) ===");

        while (true)
        {
            Console.WriteLine("\nSelect operation:");
            Console.WriteLine("1. Addition (+)");
            Console.WriteLine("2. Subtraction (-)");
            Console.WriteLine("3. Multiplication (*)");
            Console.WriteLine("4. Division (/)");
            Console.WriteLine("5. View History");
            Console.WriteLine("6. Clear History");
            Console.WriteLine("7. Exit");

            Console.Write("Enter choice: ");
            string? choice = Console.ReadLine();

            // Validate input length
            if (choice?.Length > MAX_INPUT_LENGTH)
            {
                Console.WriteLine($"Input too long. Maximum {MAX_INPUT_LENGTH} characters allowed.");
                continue;
            }

            if (choice == "7")
            {
                // Auto-clear history on exit for security
                if (history.Count > 0)
                {
                    history.Clear();
                }
                Console.WriteLine("Exiting calculator. Bye 👋");
                break;
            }

            // Handle history options (no number input needed)
            if (choice == "5")
            {
                DisplayHistory();
                continue;
            }

            if (choice == "6")
            {
                ClearHistory();
                continue;
            }

            // Only read numbers for calculation operations (1-4)
            if (choice != "1" && choice != "2" && choice != "3" && choice != "4")
            {
                Console.WriteLine("Invalid choice. Please select 1–7.");
                continue;
            }

            if (!ReadNumber("Enter first number: ", out double num1) ||
                !ReadNumber("Enter second number: ", out double num2))
            {
                Console.WriteLine("Invalid number input. Try again.");
                continue;
            }

            double result;
            bool validOperation = true;

            switch (choice)
            {
                case "1":
                    result = num1 + num2;
                    break;

                case "2":
                    result = num1 - num2;
                    break;

                case "3":
                    result = num1 * num2;
                    break;

                case "4":
                    if (Math.Abs(num2) < double.Epsilon)
                    {
                        Console.WriteLine("Error: Division by zero (or near-zero) is not allowed.");
                        continue;
                    }
                    result = num1 / num2;
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select 1–7.");
                    validOperation = false;
                    result = 0;
                    break;
            }

            if (validOperation)
            {
                // Round result to avoid floating-point precision display issues
                result = Math.Round(result, 10);
                Console.WriteLine($"Result: {result}");

                // Add to history
                string operatorSymbol = choice switch
                {
                    "1" => "+",
                    "2" => "-",
                    "3" => "*",
                    "4" => "/",
                    _ => "?"
                };

                // Implement FIFO removal when history reaches maximum size
                if (history.Count >= MAX_HISTORY)
                {
                    history.RemoveAt(0);
                }

                history.Add(new CalculationRecord(DateTime.Now, num1, operatorSymbol, num2, result));
            }
        }
    }

    static bool ReadNumber(string message, out double number)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        // Validate input length
        if (input?.Length > MAX_INPUT_LENGTH)
        {
            Console.WriteLine($"Input too long. Maximum {MAX_INPUT_LENGTH} characters allowed.");
            number = 0;
            return false;
        }

        return double.TryParse(input, out number);
    }

    static void DisplayHistory()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("No calculation history available.");
            return;
        }

        Console.WriteLine("\n=== Calculation History ===");
        Console.WriteLine($"Total calculations: {history.Count} (max: {MAX_HISTORY})\n");

        // Use foreach to avoid theoretical integer overflow
        int index = 1;
        foreach (var calc in history)
        {
            Console.WriteLine($"[{index}] {calc.Timestamp:yyyy-MM-dd HH:mm:ss} | {calc.Num1} {calc.Operator} {calc.Num2} = {calc.Result}");
            index++;
        }
        Console.WriteLine();
    }

    static void ClearHistory()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("History is already empty.");
            return;
        }

        int count = history.Count;
        history.Clear();
        Console.WriteLine($"Cleared {count} calculation(s) from history.");
    }
}
