using System;

// # Kelas           : SI-26-05
// # Kelompok        : 05
// # Anggota kelompok:
// 1. Dzikrial Nuruzzahra (110012600147)
// 2. Hardelya Ika Putri (110012600092)
// 3. Annisa Kesya Aprilianti ()
// 4. Rebecha Oktaviani (110012600347)
// 5. Siti Milatul Husnia (110012630029)

class Program
{
    // DEKLARASI DAN INISIALISASI VARIABEL SERTA ARRAY GLOBAL
    static int noAntrean = 0;
    const int MAX_PESANAN = 100;
    static int jumlahPesanan = 0;

    static string[] idPesanan = new string[MAX_PESANAN];
    static string[] namaPelanggan = new string[MAX_PESANAN];
    static string[] nomorHP = new string[MAX_PESANAN];
    static string[] jenisLayanan = new string[MAX_PESANAN];
    static double[] beratCucian = new double[MAX_PESANAN];
    static int[] totalBiaya = new int[MAX_PESANAN];

    static void Main(string[] args)
    {
        // DEKLARASI VARIABEL LOKAL MENU UTAMA
        int pilihan = 0;
        bool valid;
        string ulang = "Y";

        // PERULANGAN MENU UTAMA PROGRAM
        do
        {
            string infoAntrean = noAntrean == 0
                ? "Total Antrean Saat Ini: -"
                : $"Total Antrean Saat Ini: {noAntrean}";

            Console.WriteLine("=============================================================");
            Console.WriteLine("                  SISTEM MANAJEMEN LAUNDRY                   ");
            Console.WriteLine(infoAntrean.PadLeft(30 + (infoAntrean.Length / 2)));
            Console.WriteLine("=============================================================");
            Console.WriteLine("1. Buat Pesanan (Create)");
            Console.WriteLine("2. Lihat Daftar Antrean (Read)");
            Console.WriteLine("3. Update Data Pesanan (Update)");
            Console.WriteLine("4. Hapus Pesanan (Delete)");
            Console.WriteLine("5. Cari Pesanan (Searching)");
            Console.WriteLine("6. Filter Pesanan Berdasarkan Berat Cucian (Filtering)");
            Console.WriteLine("0. Keluar");
            Console.WriteLine("=============================================================");

            valid = false;

            // VALIDASI INPUT PILIHAN MENU (0-6)
            do
            {
                try
                {
                    Console.Write("Masukkan pilihan (0-6): ");
                    pilihan = int.Parse(Console.ReadLine()!);

                    if (pilihan >= 0 && pilihan <= 6)
                    {
                        valid = true;
                    }
                    else
                    {
                        Console.WriteLine("Error: Angka harus antara 0 sampai 6! Silakan input ulang.\n");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Input harus berupa angka! Silakan input ulang.\n");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: Angka terlalu besar! Silakan input ulang.\n");
                }

            } while (!valid);

            Console.WriteLine();

            // JALANKAN MODUL KELUAR JIKA MEMILIH 0
            if (pilihan == 0)
            {
                bool yakinKeluar = Modul_Menu_0();
                if (yakinKeluar)
                {
                    break;
                }
                else
                {
                    Console.WriteLine();
                    continue;
                }
            }

            // PEMANGGILAN MODUL SESUAI PILIHAN MENU (1-6)
            switch (pilihan)
            {
                case 1: Modul_Menu_1(); break;
                case 2: Modul_Menu_2(); break;
                case 3: Modul_Menu_3(); break;
                case 4: Modul_Menu_4(); break;
                case 5: Modul_Menu_5(); break;
                case 6: Modul_Menu_6(); break;
            }

            // KONFIRMASI KEMBALI KE MENU UTAMA
            Console.Write("\nIngin kembali ke menu? (Y/T): ");
            ulang = Console.ReadLine()!.Trim();
            Console.WriteLine();

        } while (!ulang.Equals("T", StringComparison.OrdinalIgnoreCase));

        Console.WriteLine("Program Selesai. Terima kasih!");
    }

    static bool Modul_Menu_0()
    {
        // KONFIRMASI SEBELUM KELUAR DARI PROGRAM
        Console.WriteLine("--- Keluar dari Sistem Manajemen Laundry ---");
        string konfirmasi = "";

        while (konfirmasi != "Y" && konfirmasi != "y" &&
               konfirmasi != "N" && konfirmasi != "n")
        {
            Console.Write("Yakin ingin keluar dari program? (Y/N): ");
            konfirmasi = Console.ReadLine()!.Trim();

            if (konfirmasi != "Y" && konfirmasi != "y" &&
                konfirmasi != "N" && konfirmasi != "n")
            {
                Console.WriteLine("Error: Masukkan Y atau N!");
            }
        }

        if (konfirmasi == "Y" || konfirmasi == "y")
        {
            return true;
        }
        else
        {
            Console.WriteLine("[INFO] Keluar dibatalkan. Kembali ke menu utama.");
            return false;
        }
    }

    static void Modul_Menu_1()
    {
        // MEMERIKSA KAPASITAS ANTREAN PESANAN
        if (jumlahPesanan >= MAX_PESANAN)
        {
            Console.WriteLine("Error: Kapasitas antrean pesanan sudah penuh!");
            return;
        }

        // MEMBUAT NOMOR ANTREAN DAN ID PESANAN BARU
        noAntrean++;
        string idBaru = $"A-{noAntrean:D3}";

        // INPUT DAN VALIDASI NAMA PELANGGAN
        string nama;
        do
        {
            Console.Write("Masukkan Nama Pelanggan : ");
            nama = Console.ReadLine()!.Trim();
            if (string.IsNullOrEmpty(nama))
            {
                Console.WriteLine("Error: Nama pelanggan tidak boleh kosong!");
            }
        } while (string.IsNullOrEmpty(nama));

        // INPUT DAN VALIDASI NOMOR HP
        string hp;
        do
        {
            Console.Write("Masukkan Nomor HP       : ");
            hp = Console.ReadLine()!.Trim();
            if (string.IsNullOrEmpty(hp))
            {
                Console.WriteLine("Error: Nomor HP tidak boleh kosong!");
            }
        } while (string.IsNullOrEmpty(hp));

        // LAYANAN TUNGGAL DAN TARIF PER KG (RP 7.000/KG)
        string layanan = "Laundry Kiloan";
        int tarifPerKg = 7000;

        // INPUT DAN VALIDASI BERAT CUCIAN
        double berat = 0;
        bool beratValid = false;

        do
        {
            Console.Write("Masukkan Berat Cucian (Rp. 7000/kg): ");
            string inputBerat = Console.ReadLine()!.Replace(',', '.');

            if (double.TryParse(inputBerat, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out berat) && berat > 0)
            {
                beratValid = true;
            }
            else
            {
                Console.WriteLine("Error: Berat cucian harus berupa angka lebih dari 0!");
            }
        } while (!beratValid);

        // MENGHITUNG TOTAL BIAYA DAN MENYIMPAN DATA KE ARRAY
        int total = (int)Math.Round(berat * tarifPerKg);

        idPesanan[jumlahPesanan] = idBaru;
        namaPelanggan[jumlahPesanan] = nama;
        nomorHP[jumlahPesanan] = hp;
        jenisLayanan[jumlahPesanan] = layanan;
        beratCucian[jumlahPesanan] = berat;
        totalBiaya[jumlahPesanan] = total;

        jumlahPesanan++;

        // MENAMPILKAN RINGKASAN PESANAN BARU
        Console.WriteLine("\nPesanan baru berhasil dicatat!");
        Console.WriteLine($"ID / Nomor Antrean : {idBaru}");
        Console.WriteLine($"Pelanggan          : {nama}");
        Console.WriteLine($"Nomor HP           : {hp}");
        Console.WriteLine($"Berat Cucian       : {berat} kg");
        Console.WriteLine($"Total Biaya        : Rp {total:N0}");
    }

    static void Modul_Menu_2()
    {
        // MENAMPILKAN RINGKASAN JUMLAH ANTREAN AKTIF
        Console.WriteLine($"Saat ini terdapat {jumlahPesanan} antrean pesanan aktif");

        if (jumlahPesanan == 0)
        {
            Console.WriteLine("Belum ada data pesanan yang tersimpan.");
            return;
        }

        // MENAMPILKAN SELURUH DATA PESANAN YANG TERSIMPAN
        for (int i = 0; i < jumlahPesanan; i++)
        {
            Console.WriteLine($"[{i + 1}] ID: {idPesanan[i]} | Nama: {namaPelanggan[i]} | HP: {nomorHP[i]}");
            Console.WriteLine($"Berat: {beratCucian[i]} kg | Total: Rp {totalBiaya[i]:N0}");
        }
    }

    static void Modul_Menu_3()
    {
        // MEMERIKSA KETERSEDIAAN DATA PESANAN
        Console.WriteLine("Memproses pembaruan data pesanan...");

        if (jumlahPesanan == 0)
        {
            Console.WriteLine("[INFO] Belum ada data pesanan yang dapat diperbarui.");
            return;
        }

        // INPUT ID PESANAN YANG INGIN DIPERBARUI
        string idDicari;
        do
        {
            Console.Write("Masukkan ID Pesanan yang ingin diupdate (contoh: A-001): ");
            idDicari = Console.ReadLine()!.Trim();
            if (string.IsNullOrEmpty(idDicari))
            {
                Console.WriteLine("Error: ID pesanan tidak boleh kosong!");
            }
        } while (string.IsNullOrEmpty(idDicari));

        // MENCARI POSISI INDEKS PESANAN PADA ARRAY
        int posisi = -1;
        for (int i = 0; i < jumlahPesanan; i++)
        {
            if (idPesanan[i].Equals(idDicari, StringComparison.OrdinalIgnoreCase))
            {
                posisi = i;
                break;
            }
        }

        if (posisi == -1)
        {
            Console.WriteLine($"[ERROR] Pesanan dengan ID \"{idDicari}\" tidak ditemukan!");
            return;
        }

        // SUB-MENU PEMBARUAN DATA PESANAN
        bool selesaiUpdate = false;
        while (!selesaiUpdate)
        {
            Console.WriteLine("\n=========================================");
            Console.WriteLine($"DATA PESANAN SAAT INI ({idPesanan[posisi]})");
            Console.WriteLine("=========================================");
            Console.WriteLine($"1. Nama Pelanggan : {namaPelanggan[posisi]}");
            Console.WriteLine($"2. Nomor HP       : {nomorHP[posisi]}");
            Console.WriteLine($"3. Jenis Layanan  : {jenisLayanan[posisi]}");
            Console.WriteLine($"4. Berat Cucian   : {beratCucian[posisi]} kg");
            Console.WriteLine($"   Total Biaya    : Rp {totalBiaya[posisi]:N0} (Otomatis dihitung ulang)");
            Console.WriteLine("0. Selesai Update & Kembali");
            Console.WriteLine("-----------------------------------------");
            Console.Write("Pilih bagian yang ingin diubah (0-4): ");

            if (!int.TryParse(Console.ReadLine(), out int pilihEdit))
            {
                Console.WriteLine("Error: Input harus berupa angka!");
                continue;
            }

            // PROSES UPDATE BERDASARKAN FIELD YANG DIPILIH
            switch (pilihEdit)
            {
                case 1:
                    string namaBaru;
                    do
                    {
                        Console.Write("Masukkan Nama Pelanggan baru: ");
                        namaBaru = Console.ReadLine()!.Trim();
                        if (string.IsNullOrEmpty(namaBaru))
                        {
                            Console.WriteLine("Error: Nama tidak boleh kosong!");
                        }
                    } while (string.IsNullOrEmpty(namaBaru));

                    namaPelanggan[posisi] = namaBaru;
                    Console.WriteLine("[SUKSES] Nama pelanggan berhasil diperbarui.");
                    break;

                case 2:
                    string hpBaru;
                    do
                    {
                        Console.Write("Masukkan Nomor HP baru: ");
                        hpBaru = Console.ReadLine()!.Trim();
                        if (string.IsNullOrEmpty(hpBaru))
                        {
                            Console.WriteLine("Error: Nomor HP tidak boleh kosong!");
                        }
                    } while (string.IsNullOrEmpty(hpBaru));

                    nomorHP[posisi] = hpBaru;
                    Console.WriteLine("[SUKSES] Nomor HP berhasil diperbarui.");
                    break;

                case 3:
                    jenisLayanan[posisi] = "Laundry Kiloan";
                    totalBiaya[posisi] = (int)Math.Round(beratCucian[posisi] * 7000);
                    Console.WriteLine("[SUKSES] Jenis layanan ditetapkan ke Laundry Kiloan (Rp 7.000/kg) dan total biaya diperbarui.");
                    break;

                case 4:
                    double beratBaru = 0;
                    bool beratValid = false;
                    do
                    {
                        Console.Write("Masukkan Berat Cucian baru (kg): ");
                        string inputBerat = Console.ReadLine()!.Replace(',', '.');

                        if (double.TryParse(inputBerat, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out beratBaru) && beratBaru > 0)
                        {
                            beratValid = true;
                        }
                        else
                        {
                            Console.WriteLine("Error: Berat cucian harus berupa angka lebih dari 0!");
                        }
                    } while (!beratValid);

                    beratCucian[posisi] = beratBaru;

                    // MENGHITUNG ULANG TOTAL BIAYA DENGAN TARIF RP 7.000/KG
                    int tarifAktif = 7000;
                    totalBiaya[posisi] = (int)Math.Round(beratCucian[posisi] * tarifAktif);
                    Console.WriteLine("[SUKSES] Berat cucian dan total biaya berhasil diperbarui.");
                    break;

                case 0:
                    selesaiUpdate = true;
                    Console.WriteLine($"Pembaruan untuk pesanan {idPesanan[posisi]} selesai disimpan.");
                    break;

                default:
                    Console.WriteLine("Error: Pilihan tidak valid! Masukkan angka 0 sampai 4.");
                    break;
            }
        }
    }

    static void Modul_Menu_4()
    {
        // DEKLARASI DAN INISIALISASI VARIABEL PENGHAPUSAN
        string idDicari;
        string konfirmasi;
        int posisi;

        posisi = -1;
        konfirmasi = "";

        // MEMERIKSA APAKAH ADA PESANAN YANG BISA DIHAPUS
        if (jumlahPesanan == 0)
        {
            Console.WriteLine("Belum ada pesanan yang dapat dihapus.");
            return;
        }

        // INPUT DAN VALIDASI ID PESANAN
        Console.Write("Masukkan ID Pesanan : ");
        idDicari = Console.ReadLine()!.Trim();

        while (string.IsNullOrEmpty(idDicari))
        {
            Console.WriteLine("Error: ID pesanan tidak boleh kosong!");
            Console.Write("Masukkan ID Pesanan : ");
            idDicari = Console.ReadLine()!.Trim();
        }

        // MENCARI DATA PESANAN BERDASARKAN ID
        for (int i = 0; i < jumlahPesanan; i++)
        {
            if (idPesanan[i].Equals(idDicari, StringComparison.OrdinalIgnoreCase))
            {
                posisi = i;
                break;
            }
        }

        if (posisi == -1)
        {
            Console.WriteLine("[ERROR] Pesanan tidak ditemukan!");
        }
        else
        {
            // MENAMPILKAN DETAIL PESANAN SEBELUM DIHAPUS
            Console.WriteLine("\nDetail Pesanan:");
            Console.WriteLine("- ID Pesanan : " + idPesanan[posisi]);
            Console.WriteLine("- Pelanggan  : " + namaPelanggan[posisi]);
            Console.WriteLine("- Nomor HP   : " + nomorHP[posisi]);
            Console.WriteLine("- Layanan    : " + jenisLayanan[posisi]);
            Console.WriteLine("- Berat      : " + beratCucian[posisi] + " kg");
            Console.WriteLine("- Total      : Rp " + totalBiaya[posisi].ToString("N0"));

            // KONFIRMASI PENGHAPUSAN (Y/N)
            while (konfirmasi != "Y" && konfirmasi != "y" &&
                   konfirmasi != "N" && konfirmasi != "n")
            {
                Console.Write("\nYakin ingin menghapus pesanan ini? (Y/N): ");
                konfirmasi = Console.ReadLine()!.Trim();

                if (konfirmasi != "Y" && konfirmasi != "y" &&
                    konfirmasi != "N" && konfirmasi != "n")
                {
                    Console.WriteLine("Masukkan Y atau N!");
                }
            }

            // MENGGESER ELEMEN ARRAY KE KIRI DAN MERESET SLOT TERAKHIR
            if (konfirmasi == "Y" || konfirmasi == "y")
            {
                for (int i = posisi; i < jumlahPesanan - 1; i++)
                {
                    idPesanan[i] = idPesanan[i + 1];
                    namaPelanggan[i] = namaPelanggan[i + 1];
                    nomorHP[i] = nomorHP[i + 1];
                    jenisLayanan[i] = jenisLayanan[i + 1];
                    beratCucian[i] = beratCucian[i + 1];
                    totalBiaya[i] = totalBiaya[i + 1];
                }

                jumlahPesanan--;

                idPesanan[jumlahPesanan] = "";
                namaPelanggan[jumlahPesanan] = "";
                nomorHP[jumlahPesanan] = "";
                jenisLayanan[jumlahPesanan] = "";
                beratCucian[jumlahPesanan] = 0;
                totalBiaya[jumlahPesanan] = 0;

                Console.WriteLine($"\n[SUKSES] Pesanan {idDicari} berhasil dihapus.");
            }
            else
            {
                Console.WriteLine("\n[INFO] Penghapusan dibatalkan.");
            }
        }
    }

    static void Modul_Menu_5()
    {
        // DEKLARASI DAN INISIALISASI VARIABEL PENCARIAN
        int jumlahDitemukan = 0;
        string kataKunci = "";

        // MEMERIKSA KETERSEDIAAN DATA PESANAN
        if (jumlahPesanan == 0)
        {
            Console.WriteLine("[INFO] Belum ada data pesanan.");
            Console.WriteLine("Tekan Enter untuk kembali ke menu utama...");
            Console.ReadLine();
            return;
        }

        // INPUT DAN VALIDASI NO ANTREAN / ID PESANAN
        Console.Write("Masukkan No Antrean / ID Pesanan (contoh: A-001): ");
        kataKunci = Console.ReadLine()!.Trim();

        while (string.IsNullOrEmpty(kataKunci))
        {
            Console.WriteLine("Error: No antrean / ID pesanan tidak boleh kosong!");
            Console.Write("Masukkan No Antrean / ID Pesanan (contoh: A-001): ");
            kataKunci = Console.ReadLine()!.Trim();
        }

        // MENGHITUNG JUMLAH DATA YANG COCOK DENGAN NO ANTREAN / ID PESANAN
        for (int i = 0; i < jumlahPesanan; i++)
        {
            if (idPesanan[i].ToLower().Contains(kataKunci.ToLower()))
            {
                jumlahDitemukan++;
            }
        }

        // MENAMPILKAN TABEL HASIL PENCARIAN
        if (jumlahDitemukan > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Hasil pencarian (" + jumlahDitemukan + " data ditemukan):");

            Console.WriteLine("+---------+---------------+---------------+--------+");
            Console.WriteLine("| ID      | Nama Pelanggan| Layanan       | Jumlah |");
            Console.WriteLine("+---------+---------------+---------------+--------+");

            for (int i = 0; i < jumlahPesanan; i++)
            {
                if (idPesanan[i].ToLower().Contains(kataKunci.ToLower()))
                {
                    Console.WriteLine("| " + idPesanan[i].PadRight(7) +
                        " | " + namaPelanggan[i].PadRight(13) +
                        " | " + jenisLayanan[i].PadRight(13) +
                        " | " + (beratCucian[i].ToString("0.##") + " kg").PadRight(6) + " |");
                }
            }

            Console.WriteLine("+---------+---------------+---------------+--------+");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("[INFO] Pesanan dengan no antrean \"" +
                              kataKunci + "\" tidak ditemukan.");
        }

        Console.WriteLine();
        Console.WriteLine("Tekan Enter untuk kembali ke menu utama...");
        Console.ReadLine();
    }

    static void Modul_Menu_6()
    {
        // MEMERIKSA KETERSEDIAAN DATA UNTUK DIFILTER
        Console.WriteLine("==========================================");
        Console.WriteLine(" FILTER PESANAN BERDASARKAN BERAT CUCIAN ");
        Console.WriteLine("==========================================");

        if (jumlahPesanan == 0)
        {
            Console.WriteLine("Belum ada pesanan yang dapat difilter.");
            return;
        }

        // DEKLARASI VARIABEL BATAS BERAT MINIMUM DAN MAKSIMUM
        double beratMin, beratMax;
        bool inputValid = false;

        // INPUT DAN VALIDASI RENTANG BERAT CUCIAN
        do
        {
            Console.Write("Masukkan berat minimum (kg): ");
            string inputMin = Console.ReadLine()!.Replace(',', '.');

            Console.Write("Masukkan berat maksimum (kg): ");
            string inputMax = Console.ReadLine()!.Replace(',', '.');

            bool minValid = double.TryParse(inputMin,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out beratMin);

            bool maxValid = double.TryParse(inputMax,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out beratMax);

            if (minValid && maxValid &&
                beratMin >= 0 && beratMax >= beratMin)
            {
                inputValid = true;
            }
            else
            {
                Console.WriteLine("Error: Masukkan berat yang valid!");
                Console.WriteLine("Berat maksimum harus lebih besar atau sama dengan minimum.\n");
            }

        } while (!inputValid);

        // MENAMPILKAN PESANAN YANG MASUK RENTANG BERAT
        bool ditemukan = false;

        Console.WriteLine("\nHasil Filter Pesanan:");
        Console.WriteLine("------------------------------------------");

        for (int i = 0; i < jumlahPesanan; i++)
        {
            if (beratCucian[i] >= beratMin &&
                beratCucian[i] <= beratMax)
            {
                Console.WriteLine("ID Pesanan : " + idPesanan[i]);
                Console.WriteLine("Pelanggan  : " + namaPelanggan[i]);
                Console.WriteLine("Berat      : " + beratCucian[i] + " kg");
                Console.WriteLine("Layanan    : " + jenisLayanan[i]);
                Console.WriteLine("Total Biaya: Rp " + totalBiaya[i].ToString("N0"));
                Console.WriteLine("------------------------------------------");

                ditemukan = true;
            }
        }

        if (!ditemukan)
        {
            Console.WriteLine("Tidak ada pesanan dalam rentang berat tersebut.");
        }
    }
}
