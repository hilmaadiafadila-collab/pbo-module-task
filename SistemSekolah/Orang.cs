using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class Orang
    {
        public string nama;
        public int umur;

        public virtual void Aktivitas()
        {
            Console.WriteLine("Orang sedang melakukan aktivitas.");
        }

        public void InfoOrang()
        {
            Console.WriteLine($"Nama: {nama}, Umur: {umur}");
        }
    }
}
