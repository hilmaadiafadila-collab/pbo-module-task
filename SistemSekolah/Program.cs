using System;

namespace SistemSekolah
{
    class Program
    {
        static void Main(string[] args)
        {
            Sekolah sekolah = new Sekolah();

            SiswaSMA maba = new SiswaSMA();
            maba.nama = "Mila";
            maba.umur = 17;
            maba.kelas = "11 MIPA";

            SiswaSD anak = new SiswaSD();
            anak.nama = "Athaya";
            anak.umur = 10;
            anak.kelas = "4 B";

            GuruMatematika guruMat = new GuruMatematika();
            guruMat.nama = "Pak Agus";
            guruMat.umur = 40;
            guruMat.mataPelajaran = "Matematika";

            GuruBahasa guruBhs = new GuruBahasa();
            guruBhs.nama = "Bu Tina";
            guruBhs.umur = 48;
            guruBhs.mataPelajaran = "Bahasa Inggris";

            sekolah.TambahOrang(maba);
            sekolah.TambahOrang(anak);
            sekolah.TambahOrang(guruMat);
            sekolah.TambahOrang(guruBhs);

            sekolah.DaftarOrang();

            Console.WriteLine("\n--Demonstrasi method khusus--");
            maba.UjianNasional();
            guruMat.MengajarHitung();
            anak.bermain();
            guruBhs.MengajarBahasa();

            Console.WriteLine($"\nInformasi Lengkap: Nama: {guruMat.nama}, Umur: {guruMat.umur}, Mapel: {guruMat.mataPelajaran}");

            Console.WriteLine("\n-- Jawaban Soal 5 --");
            Orang orangPolimorfik = new SiswaSD();
            orangPolimorfik.nama = "Yaya";
            orangPolimorfik.Aktivitas();
        }
    }
}