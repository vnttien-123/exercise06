using System;
using System.Linq;

class Program
{
    // Hàm kiểm tra số nguyên tố
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
            if (n % i == 0) return false;
        return true;
    }

    static void Main()
    {
        // 1. Jagged array khởi tạo sẵn
        int[][] jagged1 = new int[4][];
        jagged1[0] = new int[] { 1, 1, 1, 1, 1 };
        jagged1[1] = new int[] { 2, 2 };
        jagged1[2] = new int[] { 3, 3, 3, 3 };
        jagged1[3] = new int[] { 4, 4 };

        Console.WriteLine("Jagged Array (Ex01.1):");
        foreach (var row in jagged1)
            Console.WriteLine(string.Join(" ", row));

        // 2. Jagged array random từ input
        Console.Write("Nhap so hang: ");
        int rows = int.Parse(Console.ReadLine());
        Random rnd = new Random();
        int[][] jagged2 = new int[rows][];

        for (int i = 0; i < rows; i++)
        {
            Console.Write($"Nhap so cot cua hang {i + 1}: ");
            int cols = int.Parse(Console.ReadLine());
            jagged2[i] = new int[cols];
            for (int j = 0; j < cols; j++)
                jagged2[i][j] = rnd.Next(1, 50); // random 1..50
        }

        Console.WriteLine("\nJagged Array (Ex01.2):");
        foreach (var row in jagged2)
            Console.WriteLine(string.Join(" ", row));

        // (1) In số lớn nhất của mỗi hàng + lớn nhất toàn bộ
        int maxAll = int.MinValue;
        for (int i = 0; i < jagged2.Length; i++)
        {
            int maxRow = jagged2[i].Max();
            Console.WriteLine($"Max hang {i + 1} = {maxRow}");
            if (maxRow > maxAll) maxAll = maxRow;
        }
        Console.WriteLine($"Max toan mang = {maxAll}");

        // (2) Sắp xếp tăng dần từng hàng
        Console.WriteLine("\nJagged Array sau khi sort tung hang:");
        for (int i = 0; i < jagged2.Length; i++)
        {
            Array.Sort(jagged2[i]);
            Console.WriteLine(string.Join(" ", jagged2[i]));
        }

        // (3) In ra các số nguyên tố
        Console.WriteLine("\nCac so nguyen to trong mang:");
        foreach (var row in jagged2)
            foreach (var x in row)
                if (IsPrime(x)) Console.Write(x + " ");
        Console.WriteLine();

        // (4) Tìm vị trí của số nhập vào
        Console.Write("\nNhap so can tim: ");
        int target = int.Parse(Console.ReadLine());
        for (int i = 0; i < jagged2.Length; i++)
        {
            for (int j = 0; j < jagged2[i].Length; j++)
            {
                if (jagged2[i][j] == target)
                    Console.WriteLine($"iìm thay tai hang {i}, cot {j}");
            }
        }
    }
}
