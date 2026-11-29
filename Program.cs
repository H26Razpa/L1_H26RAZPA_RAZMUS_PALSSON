namespace GIK299_L1_h26razpa;

class Program
{
    static void Main()
    {
        // Controls whether the program continues running.
        bool isRunning = true;

        // Repeats the menu until the user chooses to exit.
        while (isRunning)
        {
            Console.WriteLine("\n=== WIND CHILL CALCULATOR ===");
            Console.WriteLine("1. Beräkna Wind Chill");
            Console.WriteLine("2. Avsluta");
            Console.Write("Välj alternativ: ");

            // Reads the user's menu choice.
            string? choice = Console.ReadLine();

            // Executes the selected menu option.
            switch (choice)
            {
                case "1":
                    Calculate.CalculateWindChill();
                    break;

                case "2":
                    Console.WriteLine("Programmet avslutas.");
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Ogiltigt menyval.");
                    break;
            }
        }
    }
}

class Calculate
{
    // Handles the Wind Chill calculation.
    public static void CalculateWindChill()
    {
        Console.WriteLine("Beräkning av Wind Chill");
    }
}
