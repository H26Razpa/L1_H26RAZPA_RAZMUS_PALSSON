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
    public static void CalculateWindChill()
    {
        // Declare variables.
        double temperature;
        double windSpeed;

        // Read temperature.
        Console.Write("Ange temperatur i Celsius: ");
        temperature = double.Parse(Console.ReadLine()!);

        // Read wind speed.
        Console.Write("Ange vindhastighet: ");
        windSpeed = double.Parse(Console.ReadLine()!);

        // Select wind speed unit.
        Console.WriteLine("\n1. km/h");
        Console.WriteLine("2. m/s");
        Console.Write("Välj enhet: ");

        string? unit = Console.ReadLine();

        // Convert m/s to km/h.
        if (unit == "2")
        {
            windSpeed = windSpeed * 3.6;
        }

        // Display the values.
        Console.WriteLine($"\nTemperatur: {temperature} °C");
        Console.WriteLine($"Vindhastighet: {windSpeed} km/h");
    }
}