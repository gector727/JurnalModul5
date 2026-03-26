using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JurnalModul5_Muh_Aqsa_Sirojudin_103082400004
{
    internal class Penjumlahan
    {
        public void JumlahTigaAngka<T>(T a, T b, T c)
        {
            dynamic tempA = a;
            dynamic tempB = b;
            dynamic tempC = c;

            Console.WriteLine("Hasil Penjumlahan: " + (tempA + tempB + tempC));
        }
    }
}
