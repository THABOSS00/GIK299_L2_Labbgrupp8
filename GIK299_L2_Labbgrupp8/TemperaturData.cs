using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_Labbgrupp8
{
    /* Ansvarar för majs temperaturdata och alla analyser.
       Arrayen är private så att bara klassens metoder kommer åt den. */
    internal class TemperaturData
    {
        /* En temperatur per dag, index 0 = 1 maj.
           Fasta värden så att vi vet vad svaren ska bli när vi testar.
           int eftersom heltal är enklare och user story 9 då inte kräver avrundning. */
        private int[] temperaturer = { 12, 10, 14, 15, 18, 20, 22, 18, 16, 10, 13, 17, 22, 25, 30, 27, 24, 18, 21, 23, 22, 26, 28, 30, 19, 21, 24, 26, 29, 25, 23 };

        /* User story 1 den skriver ut alla dagar. Dagen = i + 1 för att indexet börjar på 0 så vi gör +1 så de passar med dagarna */
        public void SkrivUtTemperaturer()
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                Console.WriteLine($"{i + 1} maj: {temperaturer[i]} °C");
            }
        }

        /* User story 2 Medeltemperatur. summan är double så att vi kan ha decimaler med. */
        public double RaknaMedelVarde()
        {
            double summa = 0;
            foreach (int temperatur in temperaturer)
            {
                summa += temperatur;
            }
            return (summa / temperaturer.Length);
        }

        /* User story 3 Högsta temperaturen. Startar på temperaturer[0] så att det fungerar med minusgrader. */
        public int HittaHogstaTemperatur()
        {
            int hogst = temperaturer[0];
            foreach (int temperatur in temperaturer)
            {
                if (temperatur > hogst)
                {
                    hogst = temperatur;
                }
            }
            return hogst;
        }

        /* User story 3 och 4 Skriver ut alla dagar med en viss temperatur.
           Återanvänds för både högsta och lägsta. */
        public void SkrivUtDagarMedTemperatur(int sokTemperatur)
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] == sokTemperatur)
                {
                    Console.WriteLine($"{i + 1} maj: {sokTemperatur} °C");
                }
            }
        }

        /* User story 4 lägsta temperaturen. Startvärde 0 gav fel svar, därför temperaturer[0]. */
        public int HittaLagstaTemperatur()
        {
            int lagst = temperaturer[0];
            foreach (int temperatur in temperaturer)
            {
                if (temperatur < lagst)
                {
                    lagst = temperatur;
                }
            }
            return lagst;
        }

        /* User story 6 Sorterar en kopia så att originalet inte ändras.
           dagar sorteras med kopian så att varje temperatur behåller sin dag. */
        public void SorteraTemperaturer(bool stigande)
        {
            int[] temperaturerKopia = new int[temperaturer.Length];
            Array.Copy(temperaturer, temperaturerKopia, temperaturer.Length);

            int[] dagar = new int[temperaturer.Length];
            for (int i = 0; i < dagar.Length; i++)
            {
                dagar[i] = i + 1;
            }

            Array.Sort(temperaturerKopia, dagar);

            if (stigande)
            {
                // Framifrån: lägst först
                for (int i = 0; i < temperaturerKopia.Length; i++)
                {
                    Console.WriteLine($"{dagar[i]} maj: {temperaturerKopia[i]} °C");
                }
            }
            else
            {
                // Bakifrån: högst först
                for (int i = temperaturerKopia.Length - 1; i >= 0; i--)
                {
                    Console.WriteLine($"{dagar[i]} maj: {temperaturerKopia[i]} °C");
                }
            }
        }

        /* User story 5: Median värdet i mitten av en sorterad kopia.
           Om det är jämnt antal ger medelvärdet av de två mittersta. */
        public double RaknaMedian()
        {
            int[] sorterade = new int[temperaturer.Length];
            Array.Copy(temperaturer, sorterade, temperaturer.Length);
            Array.Sort(sorterade);

            int mitten = sorterade.Length / 2;

            // Jämnt antal om mitten + mitten blir hela längden
            if (mitten + mitten == sorterade.Length)
            {
                return (double)(sorterade[mitten - 1] + sorterade[mitten]) / 2;
            }
            else
            {
                return sorterade[mitten];
            }
        }

        /* User story 7 Skriver ut dagar varmare än tröskelvärdet som meteorologen anger. */
        public void SkrivUtDagarOverTroskel(int troskelvarde)
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] > troskelvarde)
                {
                    Console.WriteLine($"{i + 1} maj: {temperaturer[i]} °C");
                }
            }
        }

        /* User story 8 Vald dag plus dagen före och efter.
           Kollar kanterna så att vi inte läser utanför arrayen. */
        public void SkrivUtDagMedGrannar(int dag)
        {
            int index = dag - 1;

            if (index > 0)
            {
                Console.WriteLine($"Dagen före, {dag - 1} maj: {temperaturer[index - 1]} °C");
            }
            else
            {
                Console.WriteLine("Det finns ingen dag före 1 maj.");
            }

            Console.WriteLine($"Vald dag, {dag} maj: {temperaturer[index]} °C");

            if (index < temperaturer.Length - 1)
            {
                Console.WriteLine($"Dagen efter, {dag + 1} maj: {temperaturer[index + 1]} °C");
            }
            else
            {
                Console.WriteLine("Det finns ingen dag efter 31 maj.");
            }
        }

        /* Hjälpmetod till user story 9 räknar hur många dagar som har en viss temperatur. */
        public int RaknaAntalDagarMedTemperatur(int sokTemperatur)
        {
            int antal = 0;
            foreach (int temperatur in temperaturer)
            {
                if (temperatur == sokTemperatur)
                {
                    antal++;
                }
            }
            return antal;
        }

        /* User story 9 Vanligaste temperaturen. Visar alla om flera är lika vanliga. */
        public void SkrivUtVanligasteTemperatur()
        {
            // Hitta högsta antalet förekomster
            int flestAntal = 0;
            foreach (int temperatur in temperaturer)
            {
                int antal = RaknaAntalDagarMedTemperatur(temperatur);
                if (antal > flestAntal)
                {
                    flestAntal = antal;
                }
            }

            if (flestAntal == 1)
            {
                Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
                return;
            }

            Console.WriteLine($"Vanligast förekommande temperatur ({flestAntal} gånger):");

            for (int i = 0; i < temperaturer.Length; i++)
            {
                // Hoppar över temperaturer som redan har skrivits ut
                bool redanSkriven = false;
                for (int j = 0; j < i; j++)
                {
                    if (temperaturer[j] == temperaturer[i])
                    {
                        redanSkriven = true;
                    }
                }

                if (!redanSkriven && RaknaAntalDagarMedTemperatur(temperaturer[i]) == flestAntal)
                {
                    Console.WriteLine($"{temperaturer[i]} °C");
                }
            }
        }
    }
}