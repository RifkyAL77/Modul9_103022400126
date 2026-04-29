using Modul9_103022400126;
using System;

class program
{
    static void Main(string[] args)
    {
        BankTransferConfig bankTransfer = new BankTransferConfig();
        config currentconf = bankTransfer.conf;

        if (currentconf.lang == "en")
        {
            Console.WriteLine("Please insert the amount of money to transfer:");
        }
        else if (currentconf.lang == "id")
        {
            Console.WriteLine("Masukkan jumlah uang yang akan di transfer");
        }
        int transferAmount = int.Parse(Console.ReadLine());

        int transferFee = 0;
        if (transferAmount < currentconf.transferConfig.threshold)
        {
            transferFee = currentconf.transferConfig.low_fee;
        }
        else
        {
            transferFee = currentconf.transferConfig.high_fee;
        }
        int transferTotal = transferAmount + transferFee;

        if (currentconf.lang == "en")
        {
            Console.WriteLine($"Transfer Fee = {transferFee}");
            Console.WriteLine($"total Amount = {transferTotal}");
            Console.WriteLine($"select Transfer method");
        }
        else if (currentconf.lang == "id")
        {
            Console.WriteLine($"Biaya Transfer = {transferFee}");
            Console.WriteLine($"Total Biaya = {transferTotal}");
            Console.WriteLine($"Pilih metode transfer:");
        }

        for (int i = 0; i < currentconf.methods.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {currentconf.methods[i]}");
        }

        int pilihan = int.Parse(Console.ReadLine()) - 1;
        string transferMethod = currentconf.methods[pilihan];

        if (currentconf.lang == "en")
        {
            Console.WriteLine($" Please type '{currentconf.confirmationConfig.en}' to confirm the transaction: ");
            string konfirmasi = Console.ReadLine();
            if (konfirmasi == currentconf.confirmationConfig.en)
            {
                Console.WriteLine($"The transfer is completed using {transferMethod}");
            } else
            {
                Console.WriteLine($"Transfer is cancelled");
            }
        }
        else if (currentconf.lang == "id")
        {
            Console.WriteLine($"Ketik '{currentconf.confirmationConfig.id}' untuk mengkonfirmasi transaksi: ");
            string konfirmasi = Console.ReadLine();
            if (konfirmasi == currentconf.confirmationConfig.id)
            {
                Console.WriteLine($"Proses transfer berhasil menggunakan {transferMethod}");
            }
            else
            {
                Console.WriteLine($"Transfer dibatalkan");
            }
        }
    }
}