using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace GIK299_L2_Labbgrupp8
{
    internal class TemperaturData
    {
        // Vi har använt egna tal så att vi kan lättare veta om medelvärdet högsta och minsta tal osv, och vi har använt int för att vi inte ska göra en extra steg på att omvandla till heltal.
        private int[] temperaturer = { 12, 10, 14, 15, 18, 20, 22, 18, 16, 10, 13, 17, 22, 25, 30, 27, 24, 18, 21, 23, 22, 26, 28, 30, 19, 21, 24, 26, 29, 25, 23 };
        public void SkrivUtTemperaturer()
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                Console.WriteLine($"{i + 1} maj: {temperaturer[i]} °C");
            }
        }

        public double RaknaMedelVarde()
        {
            double summa = 0;
            foreach(int temperatur in temperaturer)
            {
                summa += temperatur;
                
            }
            return (summa / temperaturer.Length);
        }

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
                // Stigande: från lägsta till högsta, alltså framifrån
                for (int i = 0; i < temperaturerKopia.Length; i++)
                {
                    Console.WriteLine($"{dagar[i]} maj: {temperaturerKopia[i]} °C");
                }
            }
            else
            {
                // Fallande: från högsta till lägsta, alltså bakifrån
                for (int i = temperaturerKopia.Length - 1; i >= 0; i--)
                {
                    Console.WriteLine($"{dagar[i]} maj: {temperaturerKopia[i]} °C");
                }
            }

        }
        public double RaknaMedian()
        {
            int[] sorterade = new int[temperaturer.Length];
            Array.Copy(temperaturer, sorterade, temperaturer.Length);
            Array.Sort(sorterade);

            int mitten = sorterade.Length / 2;

            if (mitten + mitten == sorterade.Length)
            {
                return (double)(sorterade[mitten - 1] + sorterade[mitten]) / 2;
            }
            else
            {
                return sorterade[mitten];
            }
        }



    }

}
