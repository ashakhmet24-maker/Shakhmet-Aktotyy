using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("1 – Online Store Order");
        Console.WriteLine("2 – Cinema Ticket");
        Console.WriteLine("3 – Gym Membership");
        Console.Write("Choose option (1-3): ");

        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 2)
        {
            // Input
            Console.Write("Movie Title: ");
            string movieTitle = Console.ReadLine();

            Console.Write("Number of Tickets: ");
            int tickets = Convert.ToInt32(Console.ReadLine());

            Console.Write("Price per Ticket: ");
            double price = Convert.ToDouble(Console.ReadLine());

            Console.Write("Duration of Movie (hours): ");
            double duration = Convert.ToDouble(Console.ReadLine());

            Console.Write("Screen Number: ");
            int screen = Convert.ToInt32(Console.ReadLine());

            Console.Write("First Letter of Seat Row: ");
            char row = Convert.ToChar(Console.ReadLine());

            Console.Write("Is 3D Movie (true/false): ");
            bool is3D = Convert.ToBoolean(Console.ReadLine());

            // Calculations
            double total = tickets * price;
            double perHour = total / duration;

            // Output
            Console.WriteLine("\n--- Information ---");
            Console.WriteLine("Movie: " + movieTitle);
            Console.WriteLine("Tickets: " + tickets);
            Console.WriteLine("Price: " + price);
            Console.WriteLine("Duration: " + duration);
            Console.WriteLine("Screen: " + screen);
            Console.WriteLine("Row: " + row);
            Console.WriteLine("3D: " + is3D);

            // Data types
            Console.WriteLine("\n--- Data Types ---");
            Console.WriteLine(movieTitle.GetType());
            Console.WriteLine(tickets.GetType());
            Console.WriteLine(is3D.GetType());

            // Results
            Console.WriteLine("\n--- Results ---");
            Console.WriteLine("Total Cost: " + total);
            Console.WriteLine("Cost per Hour: " + perHour);
        }
        else
        {
            Console.WriteLine("Please run again and choose option 2.");
        }

        Console.ReadKey();
    }
}
