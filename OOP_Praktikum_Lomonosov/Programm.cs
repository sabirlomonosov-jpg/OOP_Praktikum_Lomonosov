using System;
using System.Collections.Generic;

namespace OOP_Praktikum_Lomonosov
{
    public class Program
    {
        public static void Main()
        {
            List<IKujund> kujundid = new List<IKujund>();

            while (true)
            {
                Console.WriteLine("\nVali kujund: 1=Ruut, 2=Ring, 3=Kolmnurk, 4=Ristkülik, 5=Täisnurkne kolmnurk, 0=Välju");
                string valik = Console.ReadLine();

                if (valik == "0") break;

                switch (valik)
                {
                    case "1":
                        Console.Write("Sisesta ruudu küljepikkus: ");
                        if (double.TryParse(Console.ReadLine(), out double külg))
                            kujundid.Add(new Ruut(külg));
                        break;

                    case "2":
                        Console.Write("Sisesta ringi raadius: ");
                        if (double.TryParse(Console.ReadLine(), out double raadius))
                            kujundid.Add(new Ring(raadius));
                        break;

                    case "3":
                        Console.Write("Sisesta a: ");
                        bool aOk = double.TryParse(Console.ReadLine(), out double a);

                        Console.Write("Sisesta b: ");
                        bool bOk = double.TryParse(Console.ReadLine(), out double b);

                        Console.Write("Sisesta c: ");
                        bool cOk = double.TryParse(Console.ReadLine(), out double c);

                        if (aOk && bOk && cOk)
                            kujundid.Add(new Kolmnurk(a, b, c));
                        break;

                    case "4":
                        Console.Write("Sisesta pikkus: ");
                        bool pOk = double.TryParse(Console.ReadLine(), out double pikkus);

                        Console.Write("Sisesta laius: ");
                        bool lOk = double.TryParse(Console.ReadLine(), out double laius);

                        if (pOk && lOk)
                            kujundid.Add(new Ristkülik(pikkus, laius));
                        break;

                    case "5":
                        Console.Write("Sisesta kaatet a: ");
                        bool a2Ok = double.TryParse(Console.ReadLine(), out double a2);

                        Console.Write("Sisesta kaatet b: ");
                        bool b2Ok = double.TryParse(Console.ReadLine(), out double b2);

                        if (a2Ok && b2Ok)
                            kujundid.Add(new TäisnurkneKolmnurk(a2, b2));
                        break;

                    default:
                        Console.WriteLine("Tundmatu valik.");
                        break;
                }
            }

            // ========================
            // VÄLJUND
            // ========================
            Console.WriteLine("\n================ KUJUNDITE TABEL ================\n");

            Console.WriteLine("{0,-20} {1,-15} {2,-15} {3,-15}",
                "Tüüp", "Pindala", "Ümbermõõt", "Liik");

            Console.WriteLine("------------------------------------------------------------");

            foreach (var kujund in kujundid)
            {
                string liik = "-";

                if (kujund is Kolmnurk k)
                {
                    liik = k.Tüüp.ToString();
                }

                Console.WriteLine("{0,-20} {1,-15:F2} {2,-15:F2} {3,-15}",
                    kujund.GetType().Name,
                    kujund.ArvutaPindala(),
                    kujund.ArvutaÜmbermõõt(),
                    liik
                );
            }

            // ========================
            // STATISTIKA (HARJUTUS 5)
            // ========================
            Console.WriteLine("\n================ STATISTIKA ================\n");

            double kogupindala = 0;
            IKujund suurim = null;
            double suurimPindala = 0;

            foreach (var kujund in kujundid)
            {
                double pindala = kujund.ArvutaPindala();
                kogupindala += pindala;

                if (pindala > suurimPindala)
                {
                    suurimPindala = pindala;
                    suurim = kujund;
                }
            }

            Console.WriteLine($"Kogupindala: {kogupindala:F2}");

            if (suurim != null)
            {
                Console.WriteLine($"Suurim kujund: {suurim.GetType().Name} | Pindala: {suurimPindala:F2}");
            }
        }
    }
}