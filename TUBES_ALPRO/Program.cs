using System;

// # Kelas           : SI-26-05
// # Kelompok        : 05
// # Anggota kelompok:
// 1. Dzikrial Nuruzzahra (110012600147)
// 2. Hardelya Ika Putri (110012600092)
// 3. annisa kesya aprilianti (110012600232)
// 4. rebecha oktaviani (110012600347)
// 5. Siti Milatul Husnia (110012630029)

class Program
{
    static int noAntrean = 0;
    
    const int MAX_PESANAN = 100;
    static int jumlahPesanan = 0;

    static string[] idPesanan = new string[MAX_PESANAN];
    static string[] namaPelanggan = new string[MAX_PESANAN];
    static string[] nomorHP = new string[MAX_PESANAN];
    static string[] jenisLayanan = new string[MAX_PESANAN];
    static double[] beratCucian = new double[MAX_PESANAN];
    static int[] totalBiaya = new int[MAX_PESANAN];
    static string[] statusPesanan = new string[MAX_PESANAN];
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

        if (jumlahPesanan >= MAX_PESANAN)
        {
            Console.WriteLine("Error: Kapasitas antrean pesanan sudah penuh!");
            return;
        }

        noAntrean++;
        string idBaru = $"A-{noAntrean:D3}";

        // Input nama pelanggan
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

        // Input nomor HP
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

        // Pilih jenis layanan
        string layanan = "";
        int tarifPerKg = 0;
        bool layananValid = false;

        do
        {
            Console.WriteLine("\nPilih Jenis Layanan:");
            Console.WriteLine("1. Cuci Kering (Rp 6.000/kg)");
            Console.WriteLine("2. Cuci Setrika (Rp 8.000/kg)");
            Console.WriteLine("3. Setrika Saja (Rp 5.000/kg)");
            Console.Write("Pilihan layanan (1-3)   : ");

            if (int.TryParse(Console.ReadLine(), out int pilihLayanan))
            {
                switch (pilihLayanan)
                {
                    case 1:
                        layanan = "Cuci Kering";
                        tarifPerKg = 6000;
                        layananValid = true;
                        break;
                    case 2:
                        layanan = "Cuci Setrika";
                        tarifPerKg = 8000;
                        layananValid = true;
                        break;
                    case 3:
                        layanan = "Setrika Saja";
                        tarifPerKg = 5000;
                        layananValid = true;
                        break;
                    default:
                        Console.WriteLine("Error: Pilihan layanan harus 1 sampai 3!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Error: Input harus berupa angka!");
            }
        } while (!layananValid);

        // Input berat cucian
        double berat = 0;
        bool beratValid = false;

        do
        {
            Console.Write("Masukkan Berat Cucian (kg): ");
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

        // Hitung total biaya
        int total = (int)Math.Round(berat * tarifPerKg);
        string statusDefault = "Menunggu";

        // Simpan ke array pada indeks jumlahPesanan
        idPesanan[jumlahPesanan] = idBaru;
        namaPelanggan[jumlahPesanan] = nama;
        nomorHP[jumlahPesanan] = hp;
        jenisLayanan[jumlahPesanan] = layanan;
        beratCucian[jumlahPesanan] = berat;
        totalBiaya[jumlahPesanan] = total;
        statusPesanan[jumlahPesanan] = statusDefault;

        jumlahPesanan++;

        Console.WriteLine("\nPesanan baru berhasil dicatat!");
        Console.WriteLine($"ID / Nomor Antrean : {idBaru}");
        Console.WriteLine($"Pelanggan          : {nama}");
        Console.WriteLine($"Nomor HP           : {hp}");
        Console.WriteLine($"Layanan            : {layanan}");
        Console.WriteLine($"Berat Cucian       : {berat} kg");
        Console.WriteLine($"Total Biaya        : Rp {total:N0}");
        Console.WriteLine($"Status             : {statusDefault}");
    }
    
    static void Modul_Menu_2()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 2 (Lihat Daftar Antrean) ---");
        Console.WriteLine($"Saat ini terdapat {jumlahPesanan} antrean pesanan aktif (Total nomor antrean tercetak: {noAntrean}).\n");

        if (jumlahPesanan == 0)
        {
            Console.WriteLine("Belum ada data pesanan yang tersimpan.");
            return;
        }

        for (int i = 0; i < jumlahPesanan; i++)
        {
            Console.WriteLine($"[{i + 1}] ID: {idPesanan[i]} | Nama: {namaPelanggan[i]} | HP: {nomorHP[i]}");
            Console.WriteLine($"    Layanan: {jenisLayanan[i]} | Berat: {beratCucian[i]} kg | Total: Rp {totalBiaya[i]:N0} | Status: {statusPesanan[i]}");
            Console.WriteLine("-------------------------------------------------------------");
        }
    }

    static void Modul_Menu_3()
    {
        Console.WriteLine("--- Menjalankan Modul Menu 3 (Update Data Pesanan) ---");
        Console.WriteLine("Memproses pembaruan data pesanan...");

        // 1. Cek ketersediaan data
        if (jumlahPesanan == 0)
        {
            Console.WriteLine("[INFO] Belum ada data pesanan yang dapat diperbarui.");
            return;
        }

        // 2. Input ID Pesanan yang akan di-update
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

        // 3. Pencarian indeks pada array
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

        // 4. Sub-menu pembaruan data pada indeks ditemukan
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
            Console.WriteLine($"5. Status Pesanan : {statusPesanan[posisi]}");
            Console.WriteLine($"   Total Biaya    : Rp {totalBiaya[posisi]:N0} (Otomatis dihitung ulang)");
            Console.WriteLine("0. Selesai Update & Kembali");
            Console.WriteLine("-----------------------------------------");
            Console.Write("Pilih bagian yang ingin diubah (0-5): ");

            if (!int.TryParse(Console.ReadLine(), out int pilihEdit))
            {
                Console.WriteLine("Error: Input harus berupa angka!");
                continue;
            }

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
                    bool layananValid = false;
                    int tarifBaru = 0;
                    do
                    {
                        Console.WriteLine("\nPilih Jenis Layanan Baru:");
                        Console.WriteLine("1. Cuci Kering (Rp 6.000/kg)");
                        Console.WriteLine("2. Cuci Setrika (Rp 8.000/kg)");
                        Console.WriteLine("3. Setrika Saja (Rp 5.000/kg)");
                        Console.Write("Pilihan layanan (1-3): ");

                        if (int.TryParse(Console.ReadLine(), out int pilihLayanan))
                        {
                            switch (pilihLayanan)
                            {
                                case 1:
                                    jenisLayanan[posisi] = "Cuci Kering";
                                    tarifBaru = 6000;
                                    layananValid = true;
                                    break;
                                case 2:
                                    jenisLayanan[posisi] = "Cuci Setrika";
                                    tarifBaru = 8000;
                                    layananValid = true;
                                    break;
                                case 3:
                                    jenisLayanan[posisi] = "Setrika Saja";
                                    tarifBaru = 5000;
                                    layananValid = true;
                                    break;
                                default:
                                    Console.WriteLine("Error: Pilihan layanan harus 1 sampai 3!");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error: Input harus berupa angka!");
                        }
                    } while (!layananValid);

                    // Hitung ulang totalBiaya berdasarkan layanan baru & berat yang tersimpan
                    totalBiaya[posisi] = (int)Math.Round(beratCucian[posisi] * tarifBaru);
                    Console.WriteLine("[SUKSES] Jenis layanan dan total biaya berhasil diperbarui.");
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

                    // Ambil tarif sesuai jenisLayanan yang sedang aktif pada indeks tersebut
                    int tarifAktif = 0;
                    if (jenisLayanan[posisi] == "Cuci Kering") tarifAktif = 6000;
                    else if (jenisLayanan[posisi] == "Cuci Setrika") tarifAktif = 8000;
                    else if (jenisLayanan[posisi] == "Setrika Saja") tarifAktif = 5000;

                    totalBiaya[posisi] = (int)Math.Round(beratCucian[posisi] * tarifAktif);
                    Console.WriteLine("[SUKSES] Berat cucian dan total biaya berhasil diperbarui.");
                    break;

                case 5:
                    bool statusValid = false;
                    do
                    {
                        Console.WriteLine("\nPilih Status Pesanan Baru:");
                        Console.WriteLine("1. Menunggu");
                        Console.WriteLine("2. Diproses");
                        Console.WriteLine("3. Selesai");
                        Console.WriteLine("4. Diambil");
                        Console.Write("Pilihan status (1-4): ");

                        if (int.TryParse(Console.ReadLine(), out int pilihStatus))
                        {
                            switch (pilihStatus)
                            {
                                case 1:
                                    statusPesanan[posisi] = "Menunggu";
                                    statusValid = true;
                                    break;
                                case 2:
                                    statusPesanan[posisi] = "Diproses";
                                    statusValid = true;
                                    break;
                                case 3:
                                    statusPesanan[posisi] = "Selesai";
                                    statusValid = true;
                                    break;
                                case 4:
                                    statusPesanan[posisi] = "Diambil";
                                    statusValid = true;
                                    break;
                                default:
                                    Console.WriteLine("Error: Pilihan status harus 1 sampai 4!");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error: Input harus berupa angka!");
                        }
                    } while (!statusValid);

                    Console.WriteLine("[SUKSES] Status pesanan berhasil diperbarui.");
                    break;

                case 0:
                    selesaiUpdate = true;
                    Console.WriteLine($"Pembaruan untuk pesanan {idPesanan[posisi]} selesai disimpan.");
                    break;

                default:
                    Console.WriteLine("Error: Pilihan tidak valid! Masukkan angka 0 sampai 5.");
                    break;
            }
        }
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

    static void Modul_Menu_5()
    {
        Console.WriteLine("--- CARI PESANAN ---");

    // DEKLARASI VARIABEL
    int pilihanCari;
    int jumlahDitemukan;
    string kataKunci;
    bool ditemukan;

    // INISIALISASI VARIABEL
    pilihanCari = 0;
    jumlahDitemukan = 0;
    kataKunci = "";

    // MEMERIKSA JUMLAH PESANAN
    if (jumlahPesanan == 0)
    {
        Console.WriteLine("[INFO] Belum ada data pesanan.");
        Console.WriteLine("Tekan Enter untuk kembali ke menu utama...");
        Console.ReadLine();
        return;
    }

    // INPUT PILIHAN PENCARIAN
    while (pilihanCari != 1 && pilihanCari != 2)
    {
        try
        {
            Console.Write("Cari berdasarkan [1] ID Pesanan  [2] Nama Pelanggan: ");
            pilihanCari = int.Parse(Console.ReadLine()!);

            if (pilihanCari != 1 && pilihanCari != 2)
            {
                Console.WriteLine("Error: Pilihan hanya 1 atau 2!");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Input harus berupa angka!");
        }
    }

    // INPUT KATA KUNCI
    Console.Write("Masukkan kata kunci : ");
    kataKunci = Console.ReadLine()!;

    while (kataKunci == "")
    {
        Console.WriteLine("Error: Kata kunci tidak boleh kosong!");
        Console.Write("Masukkan kata kunci : ");
        kataKunci = Console.ReadLine()!;
    }

    // MENCARI DATA PESANAN
    for (int i = 0; i < jumlahPesanan; i++)
    {
        ditemukan = false;

        if (pilihanCari == 1)
        {
            if (idPesanan[i].ToLower().Contains(kataKunci.ToLower()))
            {
                ditemukan = true;
            }
        }
        else if (pilihanCari == 2)
        {
            if (namaPelanggan[i].ToLower().Contains(kataKunci.ToLower()))
            {
                ditemukan = true;
            }
        }

        if (ditemukan)
        {
            jumlahDitemukan++;
        }
    }

    // MENAMPILKAN HASIL PENCARIAN
    if (jumlahDitemukan > 0)
    {
        Console.WriteLine();
        Console.WriteLine("Hasil pencarian (" + jumlahDitemukan + " data ditemukan):");

        Console.WriteLine("+---------+---------------+---------------+--------+----------+");
        Console.WriteLine("| ID      | Nama Pelanggan| Layanan       | Jumlah | Status   |");
        Console.WriteLine("+---------+---------------+---------------+--------+----------+");

        for (int i = 0; i < jumlahPesanan; i++)
        {
            ditemukan = false;

            if (pilihanCari == 1)
            {
                if (idPesanan[i].ToLower().Contains(kataKunci.ToLower()))
                {
                    ditemukan = true;
                }
            }
            else if (pilihanCari == 2)
            {
                if (namaPelanggan[i].ToLower().Contains(kataKunci.ToLower()))
                {
                    ditemukan = true;
                }
            }

            if (ditemukan)
            {
                Console.WriteLine("| " + idPesanan[i].PadRight(7) +
                    " | " + namaPelanggan[i].PadRight(13) +
                    " | " + jenisLayanan[i].PadRight(13) +
                    " | " + (beratCucian[i].ToString("0.##") + " kg").PadRight(6) +
                    " | " + statusPesanan[i].PadRight(8) + " |");
            }
        }

        Console.WriteLine("+---------+---------------+---------------+--------+----------+");
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine("[INFO] Pesanan dengan kata kunci \"" +
                          kataKunci + "\" tidak ditemukan.");
    }

    Console.WriteLine();
    Console.WriteLine("Tekan Enter untuk kembali ke menu utama...");
    Console.ReadLine();
    }

    static void Modul_Menu_6()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine(" FILTER PESANAN BERDASARKAN BERAT CUCIAN ");
        Console.WriteLine("==========================================");

    // MEMERIKSA APAKAH ADA PESANAN
    if (jumlahPesanan == 0)
    {
        Console.WriteLine("Belum ada pesanan yang dapat difilter.");
        return;
    }

    // DEKLARASI VARIABEL
    double beratMin, beratMax;
    bool inputValid = false;

    // INPUT BATAS BERAT MINIMUM DAN MAKSIMUM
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

    // PROSES FILTER PESANAN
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
            Console.WriteLine("Total Biaya: Rp " + totalBiaya[i]);
            Console.WriteLine("Status     : " + statusPesanan[i]);
            Console.WriteLine("------------------------------------------");

            ditemukan = true;
        }
    }

    // MEMERIKSA HASIL FILTER
    if (!ditemukan)
    {
        Console.WriteLine("Tidak ada pesanan dalam rentang berat tersebut.");
    }
    }
}
