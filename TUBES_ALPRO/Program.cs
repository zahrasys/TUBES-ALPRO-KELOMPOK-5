using System;

// # Kelas           : SI-26-05
// # Kelompok        : 05
// # Anggota kelompok:
// 1. Dzikrial Nuruzzahra (110012600147)
// 2. Hardelya Ika Putri (110012600092)
// 3. annisa kesya aprilianti ()
// 4. rebecha oktaviani ()
// 5. Siti Milatul Husnia ()

class Program
{
    static int noAntrean = 0;
    static void Main(string[] args)
    {
        int pilihan = 0;
        bool valid;
        string ulang = "Y";

        do
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("       SISTEM MANAJEMEN LAUNDRY          ");
            if (noAntrean == 0)
            {
                Console.WriteLine("     Total Antrean Saat Ini: - ");
            }
            else
            {
                Console.WriteLine($"     Total Antrean Saat Ini: {noAntrean}");
            }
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

            switch (pilihan)
            {
                case 1: Modul_Menu_1(); break;
                case 2: Modul_Menu_2(); break;
                case 3: Modul_Menu_3(); break;
                case 4: Modul_Menu_4(); break;
                case 5: Modul_Menu_5(); break;
                case 6: Modul_Menu_6(); break;
                case 7: Modul_Menu_0(); break;
            }

            Console.Write("\nIngin kembali ke menu? (Y/T): ");
            ulang = Console.ReadLine()!;

        } while (ulang != "T" && ulang != "t");

        Console.WriteLine("\nProgram Selesai. Terima kasih!");
    }

    static void Modul_Menu_1()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 1 (Buat Pesanan) ---");
        noAntrean++; 
        Console.WriteLine($"Pesanan baru berhasil dicatat!");
        Console.WriteLine($"Nomor Antrean: A-{noAntrean:D3}");
    }
    
    static void Modul_Menu_2()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 2 (Lihat Daftar Antrean) ---");
        Console.WriteLine($"Saat ini terdapat {noAntrean} antrean pesanan.");
    }

    static void Modul_Menu_3()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 3 (Update Data Pesanan) ---");
        Console.WriteLine("Memproses pembaruan data pesanan...");
    }

    static void Modul_Menu_4()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 4 (Hapus Pesanan) ---");
        Console.WriteLine("Memproses pembaruan data pesanan...");

    // DEKLARASI VARIABEL
    string idDicari;
    string konfirmasi;
    int posisi;

    // INISIALISASI VARIABEL
    posisi = -1;
    konfirmasi = "";

    // MEMERIKSA JUMLAH PESANAN
    if (jumlahPesanan == 0)
    {
        Console.WriteLine("Belum ada pesanan yang dapat dihapus.");
        return;
    }

    // INPUT ID PESANAN
    Console.Write("Masukkan ID Pesanan : ");
    idDicari = Console.ReadLine()!;

    // VALIDASI INPUT ID
    while (idDicari == null || idDicari == "")
    {
        Console.WriteLine("Error: ID pesanan tidak boleh kosong!");
        Console.Write("Masukkan ID Pesanan : ");
        idDicari = Console.ReadLine()!;
    }

    // MENCARI ID PESANAN MENGGUNAKAN FOR
    for (int i = 0; i < jumlahPesanan; i++)
    {
        if (idPesanan[i] == idDicari)
        {
            posisi = i;
            break;
        }
    }

    // MEMERIKSA APAKAH ID DITEMUKAN
    if (posisi == -1)
    {
        Console.WriteLine("[ERROR] Pesanan tidak ditemukan!");
    }
    else
    {
        // MENAMPILKAN DETAIL PESANAN
        Console.WriteLine("\nDetail Pesanan:");
        Console.WriteLine("- ID Pesanan : " + idPesanan[posisi]);
        Console.WriteLine("- Pelanggan  : " + namaPelanggan[posisi]);
        Console.WriteLine("- Nomor HP   : " + nomorHP[posisi]);
        Console.WriteLine("- Layanan    : " + jenisLayanan[posisi]);
        Console.WriteLine("- Berat      : " + beratCucian[posisi] + " kg");
        Console.WriteLine("- Total      : Rp " + totalBiaya[posisi]);
        Console.WriteLine("- Status     : " + statusPesanan[posisi]);

        // KONFIRMASI HAPUS PESANAN
        while (konfirmasi != "Y" && konfirmasi != "y" &&
               konfirmasi != "N" && konfirmasi != "n")
        {
            Console.Write("\nYakin ingin menghapus pesanan ini? (Y/N): ");
            konfirmasi = Console.ReadLine()!;

            if (konfirmasi != "Y" && konfirmasi != "y" &&
                konfirmasi != "N" && konfirmasi != "n")
            {
                Console.WriteLine("Masukkan Y atau N!");
            }
        }

        // PROSES PENGHAPUSAN PESANAN
        if (konfirmasi == "Y" || konfirmasi == "y")
        {
            // MENGGESER DATA ARRAY KE KIRI
            for (int i = posisi; i < jumlahPesanan - 1; i++)
            {
                idPesanan[i] = idPesanan[i + 1];
                namaPelanggan[i] = namaPelanggan[i + 1];
                nomorHP[i] = nomorHP[i + 1];
                jenisLayanan[i] = jenisLayanan[i + 1];
                beratCucian[i] = beratCucian[i + 1];
                totalBiaya[i] = totalBiaya[i + 1];
                statusPesanan[i] = statusPesanan[i + 1];
            }

            // MENGURANGI JUMLAH PESANAN
            jumlahPesanan--;

            // MENGOSONGKAN DATA ARRAY TERAKHIR
            idPesanan[jumlahPesanan] = "";
            namaPelanggan[jumlahPesanan] = "";
            nomorHP[jumlahPesanan] = "";
            jenisLayanan[jumlahPesanan] = "";
            beratCucian[jumlahPesanan] = 0;
            totalBiaya[jumlahPesanan] = 0;
            statusPesanan[jumlahPesanan] = "";

            Console.WriteLine("\n[SUKSES] Pesanan " +
                              idDicari + " berhasil dihapus.");
        }
        else
        {
            Console.WriteLine("\n[INFO] Penghapusan dibatalkan.");
        }
    }
}
    }

    static void Modul_Menu_5()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 5 (Cari Pesanan) ---");
        Console.WriteLine("Mencari data pesanan pelanggan...");
    }

    static void Modul_Menu_6()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 6 (Filter Pesanan Berdasarkan Berat Cucian) ---");
        Console.WriteLine("Menyaring pesanan berdasarkan berat cucian...");
    }
}
