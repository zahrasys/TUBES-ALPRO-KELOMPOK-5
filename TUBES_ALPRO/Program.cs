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
        static string[] nomorHP_0505 = new string[MAX_DATA];
        static double[] beratCucian_0505 = new double[MAX_DATA];
        static double[] totalHarga_0505 = new double[MAX_DATA];
        static string[] statusCucian_0505 = new string[MAX_DATA]; // Proses / Selesai

        // Penanda jumlah data yang saat ini tersimpan di dalam array dan counter nomor antrean
        static int jumlahData = 0;
        static int counterAntrian_0505 = 0;

        static void Main(string[] args)
        {

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                TampilkanHeader("       SISTEM MANAJEMEN LAUNDRY        ");
                Console.WriteLine("1. Buat Pesanan (Create)");
                Console.WriteLine("2. Lihat Daftar Antrean (Read)");
                Console.WriteLine("3. Update Data Pesanan (Update)");
                Console.WriteLine("4. Hapus Pesanan (Delete)");
                Console.WriteLine("5. Cari Pesanan (Searching)");
                Console.WriteLine("6. Filter Pesanan (Filtering)");
                Console.WriteLine("0. Keluar");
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

            // Generate nomor antrean otomatis oleh sistem
            counterAntrian_0505++;
            string nomor = $"A-{counterAntrian_0505:D3}";
            string nama = InputTeksWajib("Masukkan Nama Pelanggan: ");
            // ===== [TAMBAHAN] Validasi Nama =====
            bool namaValid = false;
            while (!namaValid)
            {
                try
                {
                    CekNama(nama);
                    namaValid = true;
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("[Error Input] " + ex.Message + "\n");
                    nama = InputTeksWajib("Masukkan Nama Pelanggan: ");
                }
            }
            string hp = InputTeksWajib("Masukkan Nomor HP: ");
            // ===== [TAMBAHAN] Validasi Nomor HP =====
            bool hpValid = false;
            while (!hpValid)
            {
                try
                {
                    CekNomorHP(hp);
                    hpValid = true;
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("[Error Input] " + ex.Message + "\n");
                    hp = InputTeksWajib("Masukkan Nomor HP: ");
                }
            }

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
            nomorHP_0505[jumlahData] = hp;
            beratCucian_0505[jumlahData] = berat;
            totalHarga_0505[jumlahData] = harga;
            statusCucian_0505[jumlahData] = "Proses";

            jumlahData++; // Increment jumlah data

            Console.WriteLine("\n[Sukses] Pesanan baru berhasil dicatat!");
            Console.WriteLine($"Nomor Antrean : {nomor}");
            Console.WriteLine($"Pelanggan     : {nama}");
            Console.WriteLine($"Nomor HP      : {hp}");
            Console.WriteLine($"Berat Cucian  : {berat} kg");
            Console.WriteLine($"Total Biaya   : Rp {harga:N0}");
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
        // 3. UPDATE (UBAH DATA PESANAN)
        // =========================================================================
        static void UpdateStatusCucian()
        {
            Console.Clear();
            TampilkanHeader("UPDATE DATA PESANAN");

            if (jumlahData == 0)
            {
                Console.WriteLine("[INFO] Belum ada data pesanan yang dapat diperbarui.");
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

            bool selesaiUpdate = false;
            while (!selesaiUpdate)
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine($"DATA PESANAN SAAT INI ({nomorAntrian_0505[indeks]})");
                Console.WriteLine("=========================================");
                Console.WriteLine($"1. Nama Pelanggan : {namaPelanggan_0505[indeks]}");
                Console.WriteLine($"2. Nomor HP       : {nomorHP_0505[indeks]}");
                Console.WriteLine($"3. Berat Cucian   : {beratCucian_0505[indeks]} kg");
                Console.WriteLine($"4. Total Biaya    : Rp {totalHarga_0505[indeks]:N0}");
                Console.WriteLine("0. Selesai Update & Kembali");
                Console.WriteLine("-----------------------------------------");
                int pilihEdit = InputAngkaBulat("Pilih bagian yang ingin diubah (0-4): ");

                switch (pilihEdit)
                {
                    case 1:
                        namaPelanggan_0505[indeks] = InputTeksWajib("Masukkan Nama Pelanggan baru: ");
                        Console.WriteLine("\n[Sukses] Nama pelanggan berhasil diperbarui.");
                        break;

                    case 2:
                        nomorHP_0505[indeks] = InputTeksWajib("Masukkan Nomor HP baru: ");
                        Console.WriteLine("\n[Sukses] Nomor HP berhasil diperbarui.");
                        break;

                    case 3:
                        double beratBaru = InputAngkaDesimal($"Masukkan Berat Cucian baru (kg) [Rp {HARGA_PER_KG:N0}/kg]: ");
                        while (beratBaru <= 0)
                        {
                            Console.WriteLine("[Error] Berat cucian harus lebih dari 0 kg!");
                            beratBaru = InputAngkaDesimal($"Masukkan Berat Cucian baru (kg) [Rp {HARGA_PER_KG:N0}/kg]: ");
                        }

                        beratCucian_0505[indeks] = beratBaru;
                        totalHarga_0505[indeks] = HitungTotalHarga(beratBaru);
                        Console.WriteLine("\n[Sukses] Berat cucian dan total biaya berhasil diperbarui.");
                        break;

                    case 4:
                        Console.WriteLine($"\n[Info] Total biaya saat ini Rp {totalHarga_0505[indeks]:N0}. Total biaya dihitung otomatis dari Berat Cucian (3) x Rp {HARGA_PER_KG:N0}/kg.");
                        break;

                    case 0:
                        selesaiUpdate = true;
                        Console.WriteLine($"\nPembaruan untuk pesanan {nomorAntrian_0505[indeks]} selesai disimpan.");
                        break;

                    default:
                        Console.WriteLine("\n[Error] Pilihan tidak valid! Masukkan angka 0 sampai 4.");
                        break;
                }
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
            string konfirmasi = InputTeksWajib("Ketik 'Y' untuk menghapus data atau 'T' untuk membatalkan hapus data: ").ToUpper();
            while (konfirmasi != "Y" && konfirmasi != "T")
            {
                Console.WriteLine("[Error] Masukkan 'Y' untuk menghapus data atau 'T' untuk membatalkan hapus data!");
                konfirmasi = InputTeksWajib("Ketik 'Y' untuk menghapus data atau 'T' untuk membatalkan hapus data: ").ToUpper();
            }

            if (konfirmasi == "Y")
            {
                // Algoritma pergeseran elemen array ke kiri untuk menutupi data yang dihapus
                for (int i = indeks; i < jumlahData - 1; i++)
                {
                    nomorAntrian_0505[i] = nomorAntrian_0505[i + 1];
                    namaPelanggan_0505[i] = namaPelanggan_0505[i + 1];
                    nomorHP_0505[i] = nomorHP_0505[i + 1];
                    beratCucian_0505[i] = beratCucian_0505[i + 1];
                    totalHarga_0505[i] = totalHarga_0505[i + 1];
                    statusCucian_0505[i] = statusCucian_0505[i + 1];
                }

                // Mengosongkan elemen terakhir dan mengurangi jumlahData
                jumlahData--;
                nomorAntrian_0505[jumlahData] = null;
                namaPelanggan_0505[jumlahData] = null;
                nomorHP_0505[jumlahData] = null;
                beratCucian_0505[jumlahData] = 0;
                totalHarga_0505[jumlahData] = 0;
                statusCucian_0505[jumlahData] = null;

                Console.WriteLine("\n[Sukses] Data transaksi berhasil dihapus.");
            }
            else
            {
                Console.WriteLine("\n[Batal] Hapus data dibatalkan.");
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
                if (nomorAntrian_0505[i].ToLower().Contains(keyword) || namaPelanggan_0505[i].ToLower().Contains(keyword))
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
                if (nomorAntrian_0505[i] == nomor)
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

        static void CekNama(string nama)
        {
            for (int i = 0; i < nama.Length; i++)
            {
                if (!char.IsLetter(nama[i]))
                {
                    if (nama[i] != ' ')
                    {
                        throw new FormatException("Nama tidak boleh mengandung angka atau simbol!");
                    }
                }
            }
        }

        // [TAMBAHAN] Nomor HP: hanya angka, 10-13 digit, diawali 08
        static void CekNomorHP(string hp)
        {
            char[] digitValid = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

            // Cek setiap karakter harus ada di array digit
            for (int i = 0; i < hp.Length; i++)
            {
                bool adalahDigit = false;
                for (int j = 0; j < digitValid.Length; j++)
                {
                    if (hp[i] == digitValid[j])
                    {
                        adalahDigit = true;
                    }
                }

                if (!adalahDigit)
                {
                    if (char.IsLetter(hp[i]))
                    {
                        throw new FormatException("Nomor HP tidak boleh mengandung huruf!");
                    }
                    else
                    {
                        throw new FormatException("Nomor HP hanya boleh berisi angka (tanpa spasi atau simbol)!");
                    }
                }
            }

            // Cek panjang 10-13 digit, lalu cek awalan 08 (nested if)
            if (hp.Length < 10 || hp.Length > 13)
            {
                throw new FormatException("Nomor HP harus 10 sampai 13 digit!");
            }
            else
            {
                if (hp[0] != '0' || hp[1] != '8')
                {
                    throw new FormatException("Nomor HP harus diawali dengan 08!");
                }
            }
        }
    }
}
