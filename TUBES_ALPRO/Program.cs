using System;

namespace SistemManajemenLaundry
{
    class Program
    {
        // Kapasitas maksimal database menggunakan Array Statis
        const int MAX_DATA = 100;
        const double HARGA_PER_KG = 7000; // Tarif tunggal per kilogram

        // Parallel Arrays untuk menyimpan data transaksi laundry (tanpa jenis layanan)
        static string[] nomorAntrian_0505 = new string[MAX_DATA];
        static string[] namaPelanggan_0505 = new string[MAX_DATA];
        static double[] beratCucian_0505 = new double[MAX_DATA];
        static double[] totalHarga_0505 = new double[MAX_DATA];
        static string[] statusCucian_0505 = new string[MAX_DATA]; // Proses / Selesai

        // Penanda jumlah data yang saat ini tersimpan di dalam array
        static int jumlahData = 0;

        static void Main(string[] args)
        {
            // Mengisi 2 data awal (dummy) agar fitur tampil, cari, dan filter bisa langsung diuji

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                TampilkanHeader("SISTEM MANAJEMEN LAUNDRY SEDERHANA");
                Console.WriteLine("1. Tambah Transaksi Baru");
                Console.WriteLine("2. Tampilkan Semua Transaksi");
                Console.WriteLine("3. Update Status Cucian");
                Console.WriteLine("4. Hapus Data Transaksi");
                Console.WriteLine("5. Cari Transaksi berdasarkan nomor antrian/Nama");
                Console.WriteLine("6. Filter Transaksi berdasarkan Status");
                Console.WriteLine("0. Keluar Program");
                Console.WriteLine("==========================================");

                int pilihan = InputAngkaBulat("Pilih menu (0-6): ");

                switch (pilihan)
                {
                    case 1:
                        TambahTransaksi();
                        break;
                    case 2:
                        TampilkanSemuaData();
                        break;
                    case 3:
                        UpdateStatusCucian();
                        break;
                    case 4:
                        HapusTransaksi();
                        break;
                    case 5:
                        CariTransaksi();
                        break;
                    case 6:
                        FilterStatus();
                        break;
                    case 0:
                        isRunning = false;
                        Console.WriteLine("\nTerima kasih telah menggunakan sistem ini!");
                        break;
                    default:
                        Console.WriteLine("\n[Error] Pilihan menu tidak tersedia (pilih 0-6).");
                        JedaLayar();
                        break;
                }
            }
        }

        // =========================================================================
        // 1. CREATE (TAMBAH DATA)
        // =========================================================================
        static void TambahTransaksi()
        {
            Console.Clear();
            TampilkanHeader("TAMBAH TRANSAKSI BARU");

            // Pengecekan kapasitas array (Alternative Flow jika penuh)
            if (jumlahData >= MAX_DATA)
            {
                Console.WriteLine("[Error] Kapasitas penyimpanan penuh! Hapus data lama terlebih dahulu.");
                JedaLayar();
                return;
            }

            // Input Kode Order & Validasi Duplikat
            string nomor = InputTeksWajib("Masukkan nomor antrian: ").ToUpper();
            if (CariIndeksByKode(nomor) != -1)
            {
                Console.WriteLine("[Error] nomor antrian sudah terdaftar! Gunakan nomor lain.");
                JedaLayar();
                return;
            }

            string nama = InputTeksWajib("Masukkan Nama Pelanggan: ");

            // Input Berat dengan validasi angka positif
            double berat = InputAngkaDesimal($"Masukkan Berat Cucian (kg) [Rp {HARGA_PER_KG:N0}/kg]: ");
            while (berat <= 0)
            
            {
                Console.WriteLine("[Error] Berat cucian harus lebih dari 0 kg!");
                berat = InputAngkaDesimal($"Masukkan Berat Cucian (kg) [Rp {HARGA_PER_KG:N0}/kg]: ");
            }

            // Kalkulasi harga menggunakan fungsi terpisah
            double harga = HitungTotalHarga(berat);

            // Simpan ke dalam Parallel Arrays pada indeks 'jumlahData'
            nomorAntrian_0505[jumlahData] = nomor;
            namaPelanggan_0505[jumlahData] = nama;
            beratCucian_0505[jumlahData] = berat;
            totalHarga_0505[jumlahData] = harga;
            statusCucian_0505[jumlahData] = "Proses"; // Status default saat baru masuk

            jumlahData++; // Increment jumlah data

            Console.WriteLine("\n[Sukses] Data berhasil ditambahkan!");
            Console.WriteLine($"Total Biaya yang harus dibayar: Rp {harga:N0}");
            JedaLayar();
        }

        // =========================================================================
        // 2. READ (TAMPILKAN SEMUA DATA)
        // =========================================================================
        static void TampilkanSemuaData()
        {
            Console.Clear();
            TampilkanHeader("DAFTAR SEMUA TRANSAKSI LAUNDRY");

            if (jumlahData == 0)
            {
                Console.WriteLine("Belum ada data transaksi yang tersimpan.");
                JedaLayar();
                return;
            }

            CetakHeaderTabel();
            for (int i = 0; i < jumlahData; i++)
            {
                CetakBarisTabel(i);
            }
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine($"Total Transaksi: {jumlahData} data");
            JedaLayar();
        }

        // =========================================================================
        // 3. UPDATE (UBAH STATUS CUCIAN)
        // =========================================================================
        static void UpdateStatusCucian()
        {
            Console.Clear();
            TampilkanHeader("UPDATE STATUS CUCIAN");

            if (jumlahData == 0)
            {
                Console.WriteLine("Data kosong. Tidak ada yang bisa diubah.");
                JedaLayar();
                return;
            }

            string nomor = InputTeksWajib("Masukkan nomor antrian yang akan diupdate: ").ToUpper();
            int indeks = CariIndeksByKode(nomor);

            // Alternative flow jika data tidak ditemukan
            if (indeks == -1)
            {
                Console.WriteLine($"[Info] Transaksi dengan nomor '{nomor}' tidak ditemukan.");
                JedaLayar();
                return;
            }

            Console.WriteLine("\nData Ditemukan:");
            Console.WriteLine($"Pelanggan       : {namaPelanggan_0505[indeks]}");
            Console.WriteLine($"Berat Cucian    : {beratCucian_0505[indeks]} kg");
            Console.WriteLine($"Status Saat Ini : {statusCucian_0505[indeks]}");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("Pilih Status Baru:");
            Console.WriteLine("1. Proses");
            Console.WriteLine("2. Selesai (Siap Diambil)");
            int pilStatus = InputAngkaBulat("Pilihan (1/2): ");

            if (pilStatus == 1)
            {
                statusCucian_0505[indeks] = "Proses";
                Console.WriteLine("\n[Sukses] Status berhasil diubah menjadi 'Proses'.");
            }
            else if (pilStatus == 2)
            {
                statusCucian_0505[indeks] = "Selesai";
                Console.WriteLine("\n[Sukses] Status berhasil diubah menjadi 'Selesai'.");
            }
            else
            {
                Console.WriteLine("\n[Batal] Pilihan tidak valid, status tidak diubah.");
            }

            JedaLayar();
        }

        // =========================================================================
        // 4. DELETE (HAPUS DATA & GESER ARRAY)
        // =========================================================================
        static void HapusTransaksi()
        {
            Console.Clear();
            TampilkanHeader("HAPUS DATA TRANSAKSI");

            if (jumlahData == 0)
            {
                Console.WriteLine("Data kosong. Tidak ada yang bisa dihapus.");
                JedaLayar();
                return;
            }

            string nomor = InputTeksWajib("Masukkan nomor antrian yang akan dihapus: ").ToUpper();
            int indeks = CariIndeksByKode(nomor);

            if (indeks == -1)
            {
                Console.WriteLine($"[Info] Transaksi dengan nomor '{nomor}' tidak ditemukan.");
                JedaLayar();
                return;
            }

            Console.WriteLine($"\nYakin ingin menghapus transaksi milik '{namaPelanggan_0505[indeks]}' (nomor: {nomor})?");
            string konfirmasi = InputTeksWajib("Ketik 'Y' untuk ya, atau huruf lain untuk batal: ").ToUpper();

            if (konfirmasi == "Y")
            {
                // Algoritma pergeseran elemen array ke kiri untuk menutupi data yang dihapus
                for (int i = indeks; i < jumlahData - 1; i++)
                {
                 nomorAntrian_0505[i] = nomorAntrian_0505[i + 1];
                    namaPelanggan_0505[i] = namaPelanggan_0505[i + 1];
                    beratCucian_0505[i] = beratCucian_0505[i + 1];
                    totalHarga_0505[i] = totalHarga_0505[i + 1];
                    statusCucian_0505[i] = statusCucian_0505[i + 1];
                }

                // Mengosongkan elemen terakhir dan mengurangi jumlahData
                jumlahData--;
             nomorAntrian_0505[jumlahData] = null;
                namaPelanggan_0505[jumlahData] = null;
                beratCucian_0505[jumlahData] = 0;
                totalHarga_0505[jumlahData] = 0;
                statusCucian_0505[jumlahData] = null;

                Console.WriteLine("\n[Sukses] Data transaksi berhasil dihapus.");
            }
            else
            {
                Console.WriteLine("\n[Batal] Penghapusan dibatalkan.");
            }

            JedaLayar();
        }

        // =========================================================================
        // 5. SEARCHING (LINEAR SEARCH BERDASARKAN KODE ATAU NAMA)
        // =========================================================================
        static void CariTransaksi()
        {
            Console.Clear();
            TampilkanHeader("PENCARIAN DATA TRANSAKSI");

            if (jumlahData == 0)
            {
                Console.WriteLine("Data masih kosong.");
                JedaLayar();
                return;
            }

            string keyword = InputTeksWajib("Masukkan nomor antrian atau Nama Pelanggan: ").ToLower();
            bool ditemukan = false;

            Console.WriteLine("\nHasil Pencarian:");
            CetakHeaderTabel();

            // Linear Search memeriksa setiap elemen array
            for (int i = 0; i < jumlahData; i++)
            {
                if  (nomorAntrian_0505[i].ToLower().Contains(keyword) || namaPelanggan_0505[i].ToLower().Contains(keyword))
                {
                    CetakBarisTabel(i);
                    ditemukan = true;
                }
            }

            if (!ditemukan)
            {
                Console.WriteLine("|          Data tidak ditemukan untuk kata kunci tersebut.           |");
            }
            Console.WriteLine("----------------------------------------------------------------------");
            JedaLayar();
        }

        // =========================================================================
        // 6. FILTERING (SARING BERDASARKAN STATUS)
        // =========================================================================
        static void FilterStatus()
        {
            Console.Clear();
            TampilkanHeader("FILTER TRANSAKSI BERDASARKAN STATUS");

            if (jumlahData == 0)
            {
                Console.WriteLine("Data masih kosong.");
                JedaLayar();
                return;
            }

            Console.WriteLine("Pilih kategori status yang ingin ditampilkan:");
            Console.WriteLine("1. Status 'Proses'");
            Console.WriteLine("2. Status 'Selesai'");
            int pilihan = InputAngkaBulat("Pilihan (1/2): ");

            string targetStatus = "";
            if (pilihan == 1)
            {
                targetStatus = "Proses";
            }
            else if (pilihan == 2)
            {
                targetStatus = "Selesai";
            }
            else
            {
                Console.WriteLine("[Error] Pilihan filter tidak valid.");
                JedaLayar();
                return;
            }

            Console.WriteLine($"\nMenampilkan Transaksi dengan Status: {targetStatus.ToUpper()}");
            CetakHeaderTabel();

            int jumlahTampil = 0;
            for (int i = 0; i < jumlahData; i++)
            {
                if (statusCucian_0505[i] == targetStatus)
                {
                    CetakBarisTabel(i);
                    jumlahTampil++;
                }
            }

            if (jumlahTampil == 0)
            {
                Console.WriteLine($"|        Tidak ada transaksi dengan status '{targetStatus}'.               |");
            }
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine($"Ditemukan: {jumlahTampil} transaksi");
            JedaLayar();
        }

        // =========================================================================
        // FUNGSI HELPER & PENANGANAN EXCEPTION (DEFENSIVE PROGRAMMING)
        // =========================================================================

        // Fungsi menghitung total harga berdasarkan berat dan tarif tetap
        static double HitungTotalHarga(double berat)
        {
            return HARGA_PER_KG * berat;
        }

        // Fungsi mencari posisi indeks array berdasarkan Kode Order (-1 jika tidak ada)
        static int CariIndeksByKode(string nomor)
        {
            for (int i = 0; i < jumlahData; i++)
            {
                if  (nomorAntrian_0505[i] == nomor)
                {
                    return i;
                }
            }
            return -1;
        }

        // Penanganan Exception saat user memasukkan huruf pada input angka bulat
        static int InputAngkaBulat(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                try
                {
                    int hasil = int.Parse(input);
                    return hasil;
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Error Input] Harap masukkan angka bulat yang valid!\n");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("[Error Input] Angka terlalu besar atau terlalu kecil!\n");
                }
            }
        }

        // Penanganan Exception saat user memasukkan huruf pada input berat desimal
        static double InputAngkaDesimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                try
                {
                    input = input.Replace(',', '.');
                    double hasil = double.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
                    return hasil;
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Error Input] Harap masukkan angka yang valid (contoh: 2.5)!\n");
                }
            }
        }

        // Penanganan Alternative Flow jika user hanya menekan Enter (string kosong)
        static string InputTeksWajib(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input != null && input.Trim().Length > 0)
                {
                    return input.Trim();
                }
                else
                {
                    Console.WriteLine("[Error Input] Input tidak boleh kosong!\n");
                }
            }
        }

        // Fungsi tampilan antarmuka tabel agar nomor lebih rapi
        static void TampilkanHeader(string judul)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"  {judul}");
            Console.WriteLine("==========================================");
        }

        static void CetakHeaderTabel()
        {
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine("| Kode    | Nama Pelanggan       | Berat   | Total Harga   | Status  |");
            Console.WriteLine("----------------------------------------------------------------------");
        }

        static void CetakBarisTabel(int i)
        {
            Console.WriteLine($"|  {nomorAntrian_0505[i],-7} | {namaPelanggan_0505[i],-20} | {beratCucian_0505[i],4:0.0} kg | Rp {totalHarga_0505[i],10:N0} | {statusCucian_0505[i],-7} |");
        }

        static void JedaLayar()
        {
            Console.WriteLine("\nTekan ENTER untuk kembali ke menu utama...");
            Console.ReadLine();
        }
    
    }
}
