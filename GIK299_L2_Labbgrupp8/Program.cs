using GIK299_L2_Labbgrupp8;

internal class Program
{
    private static void Main(string[] args)
    {
        // Skapar ett objekt av klassen. Alla analyser anropas via objektet.
        TemperaturData majData = new TemperaturData();

        /* Menyn körs i en loop tills meteorologen väljer 0.
           Då kan hon göra flera analyser utan att starta om programmet. */
        bool fortsatt = true;
        while (fortsatt)
        {
            Console.WriteLine();
            Console.WriteLine("===== Disas temperaturanalys för maj =====");
            Console.WriteLine("1. Visa alla temperaturer");
            Console.WriteLine("2. Medeltemperatur");
            Console.WriteLine("3. Högsta temperatur");
            Console.WriteLine("4. Lägsta temperatur");
            Console.WriteLine("5. Mediantemperatur");
            Console.WriteLine("6. Sortera temperaturer");
            Console.WriteLine("7. Dagar över ett tröskelvärde");
            Console.WriteLine("8. Visa en dag samt dagen före och efter");
            Console.WriteLine("9. Vanligast förekommande temperatur");
            Console.WriteLine("0. Avsluta");
            Console.Write("Välj: ");

            string val = Console.ReadLine();
            Console.WriteLine();

            // switch väljer vad som händer beroende på meteorologens val
            switch (val)
            {
                case "1":
                    Console.WriteLine("Temperaturer i maj:");
                    majData.SkrivUtTemperaturer();
                    break;

                case "2":
                    double medel = majData.RaknaMedelVarde();
                    Console.WriteLine($"Medeltemperaturen i maj är: {medel:F1} °C");
                    break;

                case "3":
                    int hogst = majData.HittaHogstaTemperatur();
                    Console.WriteLine($"Högsta temperaturen i maj var {hogst} °C, uppmätt:");
                    majData.SkrivUtDagarMedTemperatur(hogst);
                    break;

                case "4":
                    int lagst = majData.HittaLagstaTemperatur();
                    Console.WriteLine($"Lägsta temperaturen i maj var {lagst} °C, uppmätt:");
                    majData.SkrivUtDagarMedTemperatur(lagst);
                    break;

                case "5":
                    double median = majData.RaknaMedian();
                    Console.WriteLine($"Mediantemperaturen i maj är: {median} °C");
                    break;

                case "6":
                    // Allt annat än "f" ger stigande ordning
                    Console.Write("Stigande (s) eller fallande (f)? ");
                    string ordning = Console.ReadLine();
                    bool stigande = ordning != "f";
                    if (stigande)
                    {
                        Console.WriteLine("Sorterat stigande:");
                    }
                    else
                    {
                        Console.WriteLine("Sorterat fallande:");
                    }
                    majData.SorteraTemperaturer(stigande);
                    break;

                case "7":
                    // TryParse kollar att det är ett heltal, annars frågar vi igen
                    int troskel;
                    Console.Write("Ange ett tröskelvärde (°C): ");
                    while (!int.TryParse(Console.ReadLine(), out troskel))
                    {
                        Console.Write("Det var inte ett heltal. Försök igen: ");
                    }
                    Console.WriteLine($"Dagar med temperatur över {troskel} °C:");
                    majData.SkrivUtDagarOverTroskel(troskel);
                    break;

                case "8":
                    // Kräver ett heltal mellan 1 och 31. || betyder "eller".
                    int dag;
                    Console.Write("Ange en dag i maj (1–31): ");
                    while (!int.TryParse(Console.ReadLine(), out dag) || dag < 1 || dag > 31)
                    {
                        Console.Write("Ogiltig dag. Ange ett tal mellan 1 och 31: ");
                    }
                    majData.SkrivUtDagMedGrannar(dag);
                    break;

                case "9":
                    majData.SkrivUtVanligasteTemperatur();
                    break;

                case "0":
                    fortsatt = false;
                    Console.WriteLine("Hej då!");
                    break;

                default:
                    Console.WriteLine("Ogiltigt val. Välj ett nummer mellan 0 och 9.");
                    break;
            }
        }
    }
}