using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class SiswaSMA : Siswa
    {
        public void UjianNasional()
        {
            Console.WriteLine($"{nama} sedang mengikuti Ujian Nasional.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Aktivitas Siswa SMA: {nama} sedang belajar untuk Ujian Nasional.");
        }
    }
}
