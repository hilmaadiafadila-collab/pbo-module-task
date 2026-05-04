using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class Siswa : Orang
    {
        public string kelas;

        public void Belajar()
        {
            Console.WriteLine($"{nama} sedang belajar di kelas {kelas}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Aktivitas Siswa: {nama} sedang mengikuti kegiatan belajar mengajar di kelas {kelas}");
        }
    }
}
