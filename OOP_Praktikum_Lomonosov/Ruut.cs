using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Praktikum_Lomonosov
{
    // 1. RUUT
    public class Ruut : IKujund
    {
        public double Külg { get; set; }

        public Ruut(double külg)
        {
            Külg = külg;
        }

        public double ArvutaPindala() => Külg * Külg;
        public double ArvutaÜmbermõõt() => 4 * Külg;
    }
}
