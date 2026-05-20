using System;
using System.Collections.Generic;

namespace OOPRide
{
    
    abstract class PesananTransportasi
    {
        // Encapsulation 
        private string namaPenumpang;
        private string idPesanan;
        private string lokasiTujuan;

        
        public PesananTransportasi(string nama, string id, string tujuan)
        {
            namaPenumpang = nama;
            idPesanan = id;
            lokasiTujuan = tujuan;
        }

        // Getter
        public string GetNamaPenumpang()
        {
            return namaPenumpang;
        }

        public string GetIdPesanan()
        {
            return idPesanan;
        }

        public string GetLokasiTujuan()
        {
            return lokasiTujuan;
        }

        // Setter
        public void SetNamaPenumpang(string nama)
        {
            namaPenumpang = nama;
        }

        public void SetIdPesanan(string id)
        {
            idPesanan = id;
        }

        public void SetLokasiTujuan(string tujuan)
        {
            lokasiTujuan = tujuan;
        }

        // Method umum
        public void TampilInfo()
        {
            Console.WriteLine("Nama : " + namaPenumpang);
            Console.WriteLine("ID      : " + idPesanan);
            Console.WriteLine("Tujuan  : " + lokasiTujuan);
        }

        // Abstract Method (Polymorphism)
        public abstract double HitungTarif(double jarakKm);
    }

    // INHERITANCE
    class LayananMotor : PesananTransportasi
    {
        private double tarifPerKm;

        public LayananMotor(
            string nama,
            string id,
            string tujuan,
            double tarif
        ) : base(nama, id, tujuan)
        {
            tarifPerKm = tarif;
        }

        // Override method hitungTarif
        public override double HitungTarif(double jarakKm)
        {
            return jarakKm * tarifPerKm;
        }

        public void TampilMotor(double jarakKm)
        {
            Console.WriteLine("=== LAYANAN MOTOR ===");
            TampilInfo();
            Console.WriteLine("Tarif per KM   : Rp " + tarifPerKm);
            Console.WriteLine("Jarak Tempuh   : " + jarakKm + " KM");
            Console.WriteLine("Total Tarif    : Rp " + HitungTarif(jarakKm));
        }
    }

    // INHERITANCE
    class LayananMobil : PesananTransportasi
    {
        private double tarifPerKm;
        private double biayaTol;

        public LayananMobil(
            string nama,
            string id,
            string tujuan,
            double tarif,
            double tol
        ) : base(nama, id, tujuan)
        {
            tarifPerKm = tarif;
            biayaTol = tol;
        }

        // Override method hitungTarif
        public override double HitungTarif(double jarakKm)
        {
            return (jarakKm * tarifPerKm) + biayaTol;
        }

        public void TampilMobil(double jarakKm)
        {
            Console.WriteLine("=== LAYANAN MOBIL ===");
            TampilInfo();
            Console.WriteLine("Tarif per KM   : Rp " + tarifPerKm);
            Console.WriteLine("Biaya Tol      : Rp " + biayaTol);
            Console.WriteLine("Jarak Tempuh   : " + jarakKm + " KM");
            Console.WriteLine("Total Tarif    : Rp " + HitungTarif(jarakKm));
        }
    }

    
    // CLASS RIWAYAT PERJALANAN
    // (Composition)
   
    class RiwayatPerjalanan
    {
        private string jenisLayanan;
        private double jarakKm;
        private DateTime tanggalPesan;

        public RiwayatPerjalanan(
            string jenis,
            double jarak,
            DateTime tanggal
        )
        {
            jenisLayanan = jenis;
            jarakKm = jarak;
            tanggalPesan = tanggal;
        }

        public void TampilRiwayat()
        {
            Console.WriteLine(
                jenisLayanan + " | " +
                jarakKm + " KM | " +
                tanggalPesan.ToString("dd-MM-yyyy")
            );
        }
    }

    // Composition
    class DataPerjalanan
    {
        private List<RiwayatPerjalanan> daftarRiwayat =
            new List<RiwayatPerjalanan>();

        public void TambahPerjalanan(
            string jenis,
            double jarak,
            DateTime tanggal
        )
        {
            daftarRiwayat.Add(
                new RiwayatPerjalanan(
                    jenis,
                    jarak,
                    tanggal
                )
            );
        }

        public void CetakRiwayat()
        {
            Console.WriteLine("\n=== RIWAYAT PERJALANAN ===");

            foreach (RiwayatPerjalanan perjalanan in daftarRiwayat)
            {
                perjalanan.TampilRiwayat();
            }
        }
    }

    // MAIN PROGRAM
    
    class Program
    {
        static void Main(string[] args)
        {
            // Object layanan motor
            LayananMotor motor = new LayananMotor(
                "Jefri",
                "TRX01",
                "Universitass Jember",
                2500
            );

            // Object layanan mobil
            LayananMobil mobil = new LayananMobil(
                "Abidin",
                "TRX02",
                "Stasiun Jember",
                5000,
                15000
            );

            // Menampilkan data motor
            motor.TampilMotor(10);

            Console.WriteLine();

            // Menampilkan data mobil
            mobil.TampilMobil(12);

            // Riwayat perjalanan (Composition)
            DataPerjalanan riwayat =
                new DataPerjalanan();

            riwayat.TambahPerjalanan(
                "Motor",
                10,
                DateTime.Now
            );

            riwayat.TambahPerjalanan(
                "Mobil",
                12,
                DateTime.Now
            );

            // Cetak riwayat
            riwayat.CetakRiwayat();

            Console.ReadLine();
        }
    }
}