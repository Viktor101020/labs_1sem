using System;
using System.Runtime.Intrinsics.Arm;

internal class Program
{
    private static int[] cpum = new int[20];
    private static int[] memm = new int[20];
    private static int[] tempm = new int[20];


    public static int[] Matiz(int[] x, int y)
    {
        int[] z = new int[20];
        for (int i = 1; i < 20; i++)
        {
            z[i - 1] = x[i];
        }
        z[19] = y;
        return z;
    }

    public static void Print(int[] x)
    {
        foreach (int i in x[..19])
        {
            Console.Write($"{i},");
        }
        Console.WriteLine(x[19]);
    }

    private static void Main()
    {
        var monitor = new ServerMonitor();


        monitor.DataReceived += OnDataReceived;


        monitor.Start();

        Console.WriteLine("Мониторинг запущен.");
        Console.WriteLine("Для завершения программы нажмите Enter.");


        Console.ReadLine();

        monitor.Stop();

    }
    public static void OnDataReceived(double cpu, double ram, double temperature)
    {
        // ... обновили массивы истории ...

        Console.Clear();                    // стёрли экран
        Console.WriteLine("=== МОНИТОР СЕРВЕРА ===");
        Console.WriteLine($"CPU: {cpu}%  RAM: {ram}%  Temp: {temperature} °C");
        Console.WriteLine();
    }

    private 
    
}
