using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    static int genislik = 40;
    static int yukseklik = 20;
    static int karakterX = 20;
    static int karakterY = 10; // Artık karakter her yöne gidebilir
    static int skor = 0;
    static int hedefSkor = 50;
    static string logDosyasi = "game_logs.txt";

    // Nesne yapısı: {x, y, omur}
    static List<int[]> nesneler = new List<int[]>();
    static Random rnd = new Random();

    static void Main()
    {
        File.WriteAllText(logDosyasi, $"--- YENI MEKANIK OYUN BASLADI: {DateTime.Now} ---\n");
        Console.CursorVisible = false;

        while (true)
        {
            // 1. INPUT: Her yöne hareket (Ok Tuşları)
            if (Console.KeyAvailable)
            {
                var tus = Console.ReadKey(true).Key;
                int eskiX = karakterX;
                int eskiY = karakterY;

                if (tus == ConsoleKey.LeftArrow && karakterX > 0) karakterX--;
                if (tus == ConsoleKey.RightArrow && karakterX < genislik - 1) karakterX++;
                if (tus == ConsoleKey.UpArrow && karakterY > 0) karakterY--;
                if (tus == ConsoleKey.DownArrow && karakterY < yukseklik - 1) karakterY++;

                if (karakterX != eskiX || karakterY != eskiY)
                {
                    LogYaz($"INPUT → key={tus} playerX={karakterX} playerY={karakterY}");
                }
                if (tus == ConsoleKey.Escape) break;
            }

            // 2. UPDATE: Rastgele Konumlarda Nesne Oluşturma
            if (rnd.Next(0, 100) < 15) // %15 ihtimalle yeni yıldız
            {
                int yeniX = rnd.Next(0, genislik);
                int yeniY = rnd.Next(0, yukseklik);
                int omur = rnd.Next(10, 30); // Ekranda kalma süresi (döngü sayısı)
                nesneler.Add(new int[] { yeniX, yeniY, omur });
                LogYaz($"UPDATE → itemSpawned x={yeniX} y={yeniY} life={omur}");
            }

            // 3. NESNE ÖMRÜ VE ÇARPIŞMA KONTROLÜ
            for (int i = 0; i < nesneler.Count; i++)
            {
                // Çarpışma (Yakalama)
                if (nesneler[i][0] == karakterX && nesneler[i][1] == karakterY)
                {
                    skor += 5;
                    LogYaz($"COLLISION → score={skor} x={nesneler[i][0]} y={nesneler[i][1]}");
                    nesneler.RemoveAt(i);
                    i--;
                    continue;
                }

                // Ömür Azaltma (Kaybolma mantığı)
                nesneler[i][2]--;
                if (nesneler[i][2] <= 0)
                {
                    LogYaz($"DESPAWN → item expired at x={nesneler[i][0]} y={nesneler[i][1]}");
                    nesneler.RemoveAt(i);
                    i--;
                }
            }

            EkraniCiz();

            if (skor >= hedefSkor)
            {
                LogYaz($"FINISH → Game Over. Score={skor}");
                Console.Clear();
                Console.WriteLine("TEBRİKLER! Tüm yıldızları topladınız.");
                break;
            }

            Thread.Sleep(100);
        }
    }

    static void LogYaz(string mesaj)
    {
        try { File.AppendAllText(logDosyasi, $"{DateTime.Now:HH:mm:ss} | {mesaj}\n"); } catch { }
    }

    static void EkraniCiz()
    {
        Console.SetCursorPosition(0, 0);
        Console.WriteLine($"SKOR: {skor} / {hedefSkor} | Yıldızlar rastgele belirip kayboluyor!Her biri 5 puan. 10 tane toplarsan kazanırsın");
        Console.WriteLine(new string('-', genislik + 2));

        for (int y = 0; y < yukseklik; y++)
        {
            Console.Write("|");
            for (int x = 0; x < genislik; x++)
            {
                bool nesneVar = false;
                foreach (var n in nesneler)
                {
                    if (n[0] == x && n[1] == y) { Console.Write("*"); nesneVar = true; break; }
                }

                if (!nesneVar)
                {
                    if (x == karakterX && y == karakterY) Console.Write("@");
                    else Console.Write(" ");
                }
            }
            Console.WriteLine("|");
        }
        Console.WriteLine(new string('-', genislik + 2));
    }
}