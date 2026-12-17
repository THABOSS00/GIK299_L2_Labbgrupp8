using GIK299_L2_Labbgrupp8;

internal class Program
{
    private static void Main(string[] args)
    {
        TemperaturData majData = new TemperaturData();

        majData.SkrivUtTemperaturer();

        double medelVarde = majData.RaknaMedelVarde();
        Console.WriteLine("Medelvärdet för temperaturen är: " + medelVarde.ToString("F1"));

        int hogstTemperatur = majData.HittaHogstaTemperatur();
        Console.WriteLine("Högsta temperaturen i maj var " + hogstTemperatur);

        int lagstTemperatur = majData.HittaLagstaTemperatur();
        Console.WriteLine("Lägsta temperaturen i maj var " + lagstTemperatur);

        int hogst = majData.HittaHogstaTemperatur();
        majData.SkrivUtDagarMedTemperatur(hogst);

        int lagst = majData.HittaLagstaTemperatur();
        majData.SkrivUtDagarMedTemperatur(lagst);

        majData.SorteraTemperaturer(true);
        majData.SorteraTemperaturer(false);
        majData.SkrivUtTemperaturer();

        double median = majData.RaknaMedian();
        Console.WriteLine($"Mediantemperaturen i maj är: {median} °C");
    }


}