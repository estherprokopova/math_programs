
using System.Numerics;

namespace math_program
{
    class Data
    {
        private int[] cisla = new int[100];
        private int pocet = 0;

        // 1) NAČTENÍ ZE SOUBORU
        public void read_from_file(string nazevSouboru)
        {
            string obsah = File.ReadAllText(nazevSouboru);

            // Rozdělení podle čárky
            string[] hodnoty = obsah.Split(',');

            pocet = 0;

            for (int i = 0; i < hodnoty.Length && pocet < 100; i++)
            {
                string hodnota = hodnoty[i].Trim();

                if (hodnota != "")
                {
                    cisla[pocet] = int.Parse(hodnota);
                    pocet++;
                }
            }
        }

        // 2) NAČTENÍ Z KLÁVESNICE
        public void read_from_kb()
        {
            Console.Write("Zadej počet čísel (max. 100): ");
            pocet = int.Parse(Console.ReadLine()!);

            if (pocet > 100)
            {
                pocet = 100;
            }

            for (int i = 0; i < pocet; i++)
            {
                Console.Write("Zadej číslo " + (i + 1) + ": ");
                cisla[i] = int.Parse(Console.ReadLine()!);
            }
        }

        // 3) POČET PRVKŮ
        public int get_count()
        {
            return pocet;
        }

        // 4) MINIMUM
        public int get_min()
        {
            int minimum = cisla[0];

            for (int i = 1; i < pocet; i++)
            {
                if (cisla[i] < minimum)
                {
                    minimum = cisla[i];
                }
            }

            return minimum;
        }

        // 5) MAXIMUM
        public int get_max()
        {
            int maximum = cisla[0];

            for (int i = 1; i < pocet; i++)
            {
                if (cisla[i] > maximum)
                {
                    maximum = cisla[i];
                }
            }

            return maximum;
        }

        // 6) SOUČET
        public long get_sum()
        {
            long soucet = 0;

            for (int i = 0; i < pocet; i++)
            {
                soucet = soucet + cisla[i];
            }

            return soucet;
        }

        // 7) SOUČIN
        public BigInteger get_product()
        {
            BigInteger soucin = 1;

            for (int i = 0; i < pocet; i++)
            {
                soucin = soucin * cisla[i];
            }

            return soucin;
        }

        // 8) SOUČET PŘEVRÁCENÝCH HODNOT
        public double get_inv_sum()
        {
            double soucet = 0;

            for (int i = 0; i < pocet; i++)
            {
                soucet = soucet + (1.0 / cisla[i]);
            }

            return soucet;
        }

        // 9) ARITMETICKÝ PRŮMĚR
        public double get_arithmetic_mean()
        {
            return (double)get_sum() / pocet;
        }

        // 10) GEOMETRICKÝ PRŮMĚR
        public double get_geometric_mean()
        {
            double soucin = 1;

            for (int i = 0; i < pocet; i++)
            {
                soucin = soucin * cisla[i];
            }

            return Math.Pow(soucin, 1.0 / pocet);
        }

        // 11) HARMONICKÝ PRŮMĚR
        public double get_harmonic_mean()
        {
            return pocet / get_inv_sum();
        }

        // 12) FREKVENCE
        // Pole četností je indexováno hodnotou čísla.
        // Předpokládáme nezáporná čísla.

        public int[] get_frequency()
        {
            int[] frekvence = new int[get_max() + 1];

            for (int i = 0; i < pocet; i++)
            {
                frekvence[cisla[i]]++;
            }

            return frekvence;
        }

        // 13) ABSOLUTNÍ ČETNOST
        public void write_absolute_frequency()
        {
            int[] frekvence = get_frequency();

            Console.WriteLine("Absolutní četnost:");

            for (int i = 0; i < frekvence.Length; i++)
            {
                if (frekvence[i] > 0)
                {
                    Console.WriteLine(i + ": " + frekvence[i]);
                }
            }
        }

        // 14) RELATIVNÍ ČETNOST V PROCENTECH
        public void write_relative_frequency()
        {
            int[] frekvence = get_frequency();

            Console.WriteLine("Relativní četnost:");

            for (int i = 0; i < frekvence.Length; i++)
            {
                if (frekvence[i] > 0)
                {
                    double procenta = (double)frekvence[i] / pocet * 100;

                    Console.WriteLine(i + ": " + procenta + " %");
                }
            }
        }

        // 15) GRAF
        public void write_graph()
        {
            int[] frekvence = get_frequency();

            Console.WriteLine("Graf četností:");

            for (int i = 0; i < frekvence.Length; i++)
            {
                if (frekvence[i] > 0)
                {
                    Console.Write(i + ": ");

                    for (int j = 0; j < frekvence[i]; j++)
                    {
                        Console.Write("*");
                    }

                    Console.WriteLine();
                }
            }
        }

        // 16) MODUS
        public int[] get_modus()
        {
            int[] frekvence = get_frequency();
            int nejvyssi = 0;

            for (int i = 0; i < frekvence.Length; i++)
            {
                if (frekvence[i] > nejvyssi)
                {
                    nejvyssi = frekvence[i];
                }
            }

            int pocetModu = 0;

            for (int i = 0; i < frekvence.Length; i++)
            {
                if (frekvence[i] == nejvyssi)
                {
                    pocetModu++;
                }
            }

            int[] mody = new int[pocetModu];
            int index = 0;

            for (int i = 0; i < frekvence.Length; i++)
            {
                if (frekvence[i] == nejvyssi)
                {
                    mody[index] = i;
                    index++;
                }
            }

            return mody;
        }

        // 17) MEDIÁN
        public double get_median()
        {
            int[] serazena = new int[pocet];

            for (int i = 0; i < pocet; i++)
            {
                serazena[i] = cisla[i];
            }

            Array.Sort(serazena);

            if (pocet % 2 == 1)
            {
                return serazena[pocet / 2];
            }
            else
            {
                return (serazena[pocet / 2 - 1] +
                        serazena[pocet / 2]) / 2.0;
            }
        }

        // 18) PRVNÍ KVARTIL
        public double get_q1()
        {
            int[] serazena = new int[pocet];

            for (int i = 0; i < pocet; i++)
            {
                serazena[i] = cisla[i];
            }

            Array.Sort(serazena);

            int polovina = pocet / 2;
            int pocetDolni = polovina;

            if (pocetDolni % 2 == 1)
            {
                return serazena[pocetDolni / 2];
            }
            else
            {
                return (serazena[pocetDolni / 2 - 1] +
                        serazena[pocetDolni / 2]) / 2.0;
            }
        }

        // 19) TŘETÍ KVARTIL
        public double get_q3()
        {
            int[] serazena = new int[pocet];

            for (int i = 0; i < pocet; i++)
            {
                serazena[i] = cisla[i];
            }

            Array.Sort(serazena);

            int zacatek = pocet / 2;
            int pocetHorni = pocet - zacatek;

            if (pocetHorni % 2 == 1)
            {
                return serazena[zacatek + pocetHorni / 2];
            }
            else
            {
                return (serazena[zacatek + pocetHorni / 2 - 1] +
                        serazena[zacatek + pocetHorni / 2]) / 2.0;
            }
        }

        // 20) ROZPTYL
        public double get_variance()
        {
            double prumer = get_arithmetic_mean();
            double soucet = 0;

            for (int i = 0; i < pocet; i++)
            {
                double rozdil = cisla[i] - prumer;
                soucet = soucet + rozdil * rozdil;
            }

            return soucet / pocet;
        }

        // 21) SMĚRODATNÁ ODCHYLKA
        public double get_standard_deviation()
        {
            return Math.Sqrt(get_variance());
        }

        // 22) 90. PERCENTIL
        public double get_p90()
        {
            int[] serazena = new int[pocet];

            for (int i = 0; i < pocet; i++)
            {
                serazena[i] = cisla[i];
            }

            Array.Sort(serazena);

            double pozice = (pocet - 1) * 0.90;
            int index = (int)pozice;

            if (index + 1 < pocet)
            {
                return serazena[index] +
                       (serazena[index + 1] - serazena[index]) *
                       (pozice - index);
            }
            else
            {
                return serazena[index];
            }
        }

        // 23) VÝPIS DAT
        public void write_data()
        {
            Console.WriteLine("Načtená data:");

            for (int i = 0; i < pocet; i++)
            {
                Console.Write(cisla[i] + " ");
            }

            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            Data data = new Data();

            // NAČTENÍ ZE SOUBORU
            string cesta = Path.Combine(
                Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName,
                "data.txt"
            );

            data.read_from_file(cesta);

            // PŘÍPADNĚ NAČTENÍ Z KLÁVESNICE
            // data.read_from_kb();

            // VÝPIS DAT
            data.write_data();

            // POČET
            Console.WriteLine("Počet: " + data.get_count());

            // MINIMUM A MAXIMUM
            Console.WriteLine("Minimum: " + data.get_min());
            Console.WriteLine("Maximum: " + data.get_max());

            // SOUČET A SOUČIN
            Console.WriteLine("Součet: " + data.get_sum());
            Console.WriteLine("Součin: " + data.get_product());

            // PRŮMĚRY
            Console.WriteLine("Aritmetický průměr: " + data.get_arithmetic_mean());
            Console.WriteLine("Geometrický průměr: " + data.get_geometric_mean());
            Console.WriteLine("Harmonický průměr: " + data.get_harmonic_mean());

            // PŘEVRÁCENÉ HODNOTY
            Console.WriteLine("Součet převrácených hodnot: " + data.get_inv_sum());

            // ČETNOSTI
            data.write_absolute_frequency();
            data.write_relative_frequency();

            // GRAF
            data.write_graph();

            // MODUS
            int[] mody = data.get_modus();

            Console.Write("Modus: ");

            for (int i = 0; i < mody.Length; i++)
            {
                Console.Write(mody[i] + " ");
            }

            Console.WriteLine();

            // MEDIÁN
            Console.WriteLine("Medián: " + data.get_median());

            // KVARTILY
            Console.WriteLine("Q1: " + data.get_q1());
            Console.WriteLine("Q3: " + data.get_q3());

            // PERCENTIL
            Console.WriteLine("90. percentil: " + data.get_p90());

            // ROZPTYL A SMĚRODATNÁ ODCHYLKA
            Console.WriteLine("Rozptyl: " + data.get_variance());
            Console.WriteLine("Směrodatná odchylka: " + data.get_standard_deviation());
        }
    }
}