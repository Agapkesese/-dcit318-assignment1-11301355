using System;

class GradeCalculator
{
    public static void CalculateGrade()
    {
        Console.Write("Enter your numerical grade (0–100): ");
        string? input = Console.ReadLine();

        if (input != null && int.TryParse(input, out int grade))
        {
            if (grade >= 0 && grade <= 100)
            {
                string letterGrade;

                if (grade >= 90)
                    letterGrade = "A";
                else if (grade >= 80)
                    letterGrade = "B";
                else if (grade >= 70)
                    letterGrade = "C";
                else if (grade >= 60)
                    letterGrade = "D";
                else
                    letterGrade = "F";

                Console.WriteLine($"Your letter grade is: {letterGrade}");
            }
            else
            {
                Console.WriteLine("Error: Grade must be between 0 and 100.");
            }
        }
        else
        {
            Console.WriteLine("Error: Invalid input. Please enter a number.");
        }
    }
}

class TicketPriceCalculator
{
    public static void CalculateTicketPrice()
    {
        Console.Write("Enter your age: ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int age))
        {
            decimal ticketPrice;

            if (age <= 12 || age >= 65)
            {
                ticketPrice = 7.00m;
            }
            else
            {
                ticketPrice = 10.00m;
            }

            Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");
        }
        else
        {
            Console.WriteLine("Error: Please enter a valid number for age.");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose an option:");
        Console.WriteLine("1. Grade Calculator");
        Console.WriteLine("2. Ticket Price Calculator");
        Console.Write("Enter your choice (1 or 2): ");
        
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                GradeCalculator.CalculateGrade();
                break;
            case "2":
                TicketPriceCalculator.CalculateTicketPrice();
                break;
            default:
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                break;
        }
    }
}
