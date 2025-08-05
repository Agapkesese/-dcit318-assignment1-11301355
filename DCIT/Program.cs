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

class TriangleIdentifier
{
    public static void IdentifyTriangle()
    {
        Console.WriteLine("Enter the lengths of the three sides of the triangle:");
        
        Console.Write("Side 1: ");
        bool s1Valid = int.TryParse(Console.ReadLine(), out int side1);

        Console.Write("Side 2: ");
        bool s2Valid = int.TryParse(Console.ReadLine(), out int side2);

        Console.Write("Side 3: ");
        bool s3Valid = int.TryParse(Console.ReadLine(), out int side3);

        if (s1Valid && s2Valid && s3Valid && side1 > 0 && side2 > 0 && side3 > 0)
        {
            if (side1 == side2 && side2 == side3)
            {
                Console.WriteLine("The triangle is Equilateral.");
            }
            else if (side1 == side2 || side1 == side3 || side2 == side3)
            {
                Console.WriteLine("The triangle is Isosceles.");
            }
            else
            {
                Console.WriteLine("The triangle is Scalene.");
            }
        }
        else
        {
            Console.WriteLine("Error: Please enter valid positive numbers for all sides.");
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
        Console.WriteLine("3. Triangle Type Identifier");
        Console.Write("Enter your choice (1, 2, or 3): ");

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                GradeCalculator.CalculateGrade();
                break;
            case "2":
                TicketPriceCalculator.CalculateTicketPrice();
                break;
            case "3":
                TriangleIdentifier.IdentifyTriangle();
                break;
            default:
                Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                break;
        }
    }
}
