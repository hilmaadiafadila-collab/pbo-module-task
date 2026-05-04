using System;
using System.Collections.Generic;
using System.Text;

namespace SistemSekolah
{
    public class Sekolah
    {
        public List<Orang> daftarOrang = new List<Orang>();

        public void TambahOrang(Orang orangBaru)
        {
            daftarOrang.Add(orangBaru);
            Console.WriteLine($"Berhasil menambahkan {orangBaru.nama} ke sistem sekolah.");
        }

        public void DaftarOrang()
        {
            Console.WriteLine("\nDaftar Seluruh Orang di Sekolah:");
            foreach (var orang in daftarOrang)
            {
                orang.InfoOrang();
                orang.Aktivitas();
                Console.WriteLine("--------------------------------------------------");
            }
        }
    }
}
