using System;

internal class Program
{
    private static int[] cpum = new int[20];
    private static int[] memm = new int[20];
    private static int[] tempm = new int[20];


    public static int[] Matiz(int[] x, int y)
    {
        int[] z = new int[20];
        for (int i=1; i<20; i++)
        {
            z[i-1]=x[i];
        }
        z[19] = y;
        return z;
    }

    public static void PrintGraf(int x,bool F)
    {
        Console.Write('[');
        for (int i = 0; i < 20; i++)
        {
            if (i < (int)((x-x%5)/5))
            {
                Console.Write('█');
            }
            else
            {
                Console.Write('-');
            }
        }
        Console.Write(']');
        if (F)
        {
            Console.Write("  |  ");
        }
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

        Console.SetCursorPosition(0, 3);

        cpum = Matiz(cpum, Convert.ToInt32(cpu));
        memm = Matiz(memm, Convert.ToInt32(ram));
        tempm = Matiz(tempm, Convert.ToInt32(temperature));

        Console.WriteLine($"CPU: {Convert.ToInt32(cpu)}%                |  RAM: {Convert.ToInt32(ram)}%                |  Temperature: {Convert.ToInt32(temperature)} °C");
        for (int i = 19; i >= 0; i--)
        {
            PrintGraf(Convert.ToInt32(cpum[i]), true);
            PrintGraf(Convert.ToInt32(memm[i]), true);
            PrintGraf(Convert.ToInt32(tempm[i]), false);
            Console.WriteLine();
        }
    }
}
