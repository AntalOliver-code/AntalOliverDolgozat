using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace AntalOliverDolgozat
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];
        //tzt
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1:
                        HelyekKiirasa();
                        break;
                    case 2:
                        Foglalas();
                        break;
                    case 3:
                        Lemondas();
                        break;
                    case 4:
                        Statisztika();
                        break;
                    case 5:
                        ElsoSzabadHely();
                        break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont.");
                        break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5)
            {
                return 3000;
            }
            else if (helyszam <= 15)
            {
                return 2500;
            }
            else
            {
                return 2000;
            }
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            string jel;
            Console.WriteLine("TODO: mind a 20 hely száma, O/X állapota és jegyára.");
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i])
                {
                    jel = "X";
                }
                else
                {
                    jel = "O";
                }
                if (i < 9)
                {
                    Console.WriteLine($"{i + 1}. hely\t\t{jel}\t{HelyAra(i + 1)} Ft");
                }
                else
                {
                    Console.WriteLine($"{i + 1}. hely\t{jel}\t{HelyAra(i + 1)} Ft");
                }
            }
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            Console.WriteLine("TODO: helyszám bekérése, ellenőrzése, foglalás.");
            int valasztas = SzamBekeres("Helyszám (1–20): ");
            if (valasztas > 0 && valasztas < 21)
            {
                if (Foglalt[valasztas - 1])
                {
                    Console.WriteLine("Ez a hely már foglalt!");
                }
                else
                {
                    Console.WriteLine("Sikeres vásárlás!");
                    Console.WriteLine($"Jegy ára: {HelyAra(valasztas)}");
                    Foglalt.SetValue(true, valasztas - 1);
                }
            }
            else
            {
                Console.WriteLine("Hibás helyszám!");
            }
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            Console.WriteLine("TODO: egy meglévő foglalás lemondása.");
            int valasztas = SzamBekeres("Helyszám (1–20): ");
            if (valasztas > 0 && valasztas < 21)
            {
                if (Foglalt[valasztas - 1])
                {
                    Console.WriteLine("Sikeres lemondás!");
                    Foglalt.SetValue(false, valasztas - 1);
                }
                else
                {
                    Console.WriteLine("Ez a hely nincs lefoglalva. Nem lehet lemondani!");
                }
            }
            else
            {
                Console.WriteLine("Hibás helyszám!");
            }
        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            int fog = 0;
            int szab = 0;
            int osszeg = 0;
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i])
                {
                    fog++;
                }
                else
                {
                    szab++;
                }
            }
            Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");
            Console.WriteLine($"Foglalt helyek száma: {fog}\t Szabad helyek száma: {szab}");
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i])
                {
                    osszeg += HelyAra(i + 1);
                }
            }
            Console.WriteLine($"A foglalásokból származó bevétel: {osszeg} Ft.");
            Console.WriteLine($"A kihasználtság: {fog / 20 * 100}");
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            int sorszam = 0;
            Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (!Foglalt[i])
                {
                    sorszam = i + 1;
                    break;
                }
            }
            if (sorszam == 0)
            {
                Console.WriteLine("Nincs szabad hely!");
            }
            else
            {
                Console.WriteLine($"Az első szabad hely sorszáma: {sorszam}.");
            }
        }
    }
}