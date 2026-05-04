using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class SiswaSD : Siswa
    {
        public void bermain()
        {
            Console.WriteLine($"{nama} sedang bermain di taman sekolah.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Aktivitas Siswa SD: {nama} sedang belajar membaca dan menulis.");
        }
    }
}
