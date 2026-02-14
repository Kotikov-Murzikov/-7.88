
using System;
class Program
{
    static void Main()
    {
        Console.Write("Kolichestvo n: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("x: ");
        int x = int.Parse(Console.ReadLine());

        int h = 0;
        for (int i = 1; i <= n; i++)
        {
            int c = int.Parse(Console.ReadLine());
            if (c < 0)
                h++;
        }
        bool e = h > x;
        Console.WriteLine($"{h}, {e}");


    }
}