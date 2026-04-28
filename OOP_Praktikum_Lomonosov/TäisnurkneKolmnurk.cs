using System;

namespace OOP_Praktikum_Lomonosov
{
    public class TäisnurkneKolmnurk : IKujund
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; private set; }

        public TäisnurkneKolmnurk(double a, double b)
        {
            A = a;
            B = b;
            C = Math.Sqrt(a * a + b * b); // Pythagorase teoreem
        }

        public double ArvutaPindala()
        {
            return (A * B) / 2;
        }

        public double ArvutaÜmbermõõt()
        {
            return A + B + C;
        }
    }
}