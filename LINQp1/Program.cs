using System;
using System.Collections.Generic;
using System.Linq;
                  //Võ Văn Thành Đạt-2415053122204-225LTC#01
namespace BT_LINQ_1_7
{
    class Program
    {
        static void Main(string[] args)
        {

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            // ================= Bài 1 =================
            var soChan = numbers.Where(x => x % 2 == 0);
            Console.WriteLine("Bai 1 - So chan:");
            foreach (var n in soChan)
                Console.Write(n + " ");
            Console.WriteLine();

            // ================= Bài 2 =================
            var soLonHon5 = numbers.Where(x => x > 5);
            Console.WriteLine("Bai 2 - So > 5:");
            foreach (var n in soLonHon5)
                Console.Write(n + " ");
            Console.WriteLine();

            // ================= Bài 3 =================
            var tangDan = numbers.OrderBy(x => x);
            Console.WriteLine("Bai 3 - Sap xep tang dan:");
            foreach (var n in tangDan)
                Console.Write(n + " ");
            Console.WriteLine();

            // ================= Bài 4 =================
            var giamDan = numbers.OrderByDescending(x => x);
            Console.WriteLine("Bai 4 - Sap xep giam dan:");
            foreach (var n in giamDan)
                Console.Write(n + " ");
            Console.WriteLine();

            // ================= Bài 5 =================
            var binhPhuong = numbers.Select(x => x * x);
            Console.WriteLine("Bai 5 - Binh phuong cac so:");
            foreach (var n in binhPhuong)
                Console.Write(n + " ");
            Console.WriteLine();

            // ================= Bài 6 =================
            int demChan = numbers.Count(x => x % 2 == 0);
            Console.WriteLine("Bai 6 - So luong so chan: " + demChan);

            // ================= Bài 7 =================
            bool coLonHon10 = numbers.Any(x => x > 10);
            Console.WriteLine("Bai 7 - Co so > 10 khong: " + coLonHon10);
        }
    }
}
