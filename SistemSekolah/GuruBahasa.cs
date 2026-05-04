using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class GuruBahasa : Guru
    {
        public void MengajarBahasa()
        {
            Console.WriteLine($"{nama} sedang melatih siswa berpidato dalam bahasa inggris.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Aktivitas Guru: {nama} sedang mengoreksi karya sastra siswa.");
        }
    }
}
