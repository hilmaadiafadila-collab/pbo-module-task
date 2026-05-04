using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class GuruMatematika : Guru
    {
        public void MengajarHitung()
        {
            Console.WriteLine($"{nama} sedang menjelaskan rumus Pythagoras di papan tulis.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Aktivitas Guru: {nama} sedang mengoreksi hasil ujian matematika.");
        }
    }
}
