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
        double wct;

        // Read and validate temperature.
        Console.Write("Ange temperatur i Celsius: ");

        while (!double.TryParse(Console.ReadLine(), out temperature))
        {
            Console.Write("Ogiltig temperatur. Försök igen: ");
        }

        // Select wind speed unit.
        Console.WriteLine("\n1. km/h");
        Console.WriteLine("2. m/s");
        Console.Write("Välj enhet: ");

        string? unit = Console.ReadLine();

        // Validate the selected unit.
        while (unit != "1" && unit != "2")
        {
            Console.Write("Ogiltig enhet. Välj 1 eller 2: ");
            unit = Console.ReadLine();
        }

        // Display the selected unit.
        if (unit == "1")
        {
            Console.Write("Ange vindhastighet i km/h: ");
        }
        else
        {
            Console.Write("Ange vindhastighet i m/s: ");
        }

        // Read and validate wind speed.
        while (!double.TryParse(Console.ReadLine(), out windSpeed)
               || windSpeed < 0)
        {
            Console.Write("Ogiltig vindhastighet. Försök igen: ");
        }

        // Convert m/s to km/h.
        if (unit == "2")
        {
            windSpeed = windSpeed * 3.6;
        }

        // DEBUG (part 2): Breakpoint on the line below.
        // Test values: temperature = -10 °C, windSpeed = 5 m/s.
        // Before Step Over: windSpeed = 18, wct = 0.
        // After Step Over: wct = -17.446593255601641.
        // Reflection: I could verify that the wind speed was
        // converted to km/h before the WCT calculation.

        // Calculate Wind Chill Temperature.
        wct = 13.12 + 0.6215 * temperature
            - 11.37 * Math.Pow(windSpeed, 0.16)
            + 0.3965 * temperature * Math.Pow(windSpeed, 0.16);

        // Display results.
        Console.WriteLine("\n=== RESULTAT ===");
        Console.WriteLine($"Temperatur: {temperature} °C");
        Console.WriteLine($"Vindhastighet: {windSpeed:F1} km/h");
        Console.WriteLine($"Wind chill-faktorn är {wct:F1} grader.");

        // Classify the WCT value.
        if (wct > -25)
        {
            Console.WriteLine("Kallt");
        }
        else if (wct >= -35)
        {
            Console.WriteLine("Mycket kallt");
        }
        else if (wct >= -60)
        {
            Console.WriteLine("Risk för frostskada");
        }
        else
        {
            Console.WriteLine("Stor risk för frostskada");
        }
    }
}

