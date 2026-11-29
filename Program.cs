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
        // Variables for temperature and wind speed.
        double temperature;
        double windSpeed;

        // Reads and converts the temperature to a double.
        Console.Write("Ange temperatur i Celsius: ");
        temperature = double.Parse(Console.ReadLine()!);

        // Reads and converts the wind speed to a double.
        Console.Write("Ange vindhastighet: ");
        windSpeed = double.Parse(Console.ReadLine()!);

        // Displays the entered values.
        Console.WriteLine($"Temperatur: {temperature} °C");
        Console.WriteLine($"Vindhastighet: {windSpeed}");
    }
}