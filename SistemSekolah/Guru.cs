using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class Guru : Orang
    {
        public string mataPelajaran;

        public void Mengajar()
        {
            Console.WriteLine($"{nama} sedang mengajar mata pelajaran {mataPelajaran}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Aktivitas Guru: {nama} sedang menyiapkan materi {mataPelajaran}");
        }
    }
}
