using System;
using System.Collections.Generic;
using System.Linq;
    //Võ Văn Thành Đạt-2415053122204-225LTC#01
namespace BT_LINQ_15_20
{
    class Student
    {
        public string Name { get; set; }
        public double Score { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // ================= Bài 15 =================
            List<int> list1 = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

            var khongTrung = list1.Distinct();

            Console.WriteLine("Bai 15 - Danh sach sau khi bo trung:");
            foreach (var n in khongTrung)
                Console.Write(n + " ");

            // ================= Bài 16 =================
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            int tong = numbers.Sum();

            Console.WriteLine("\n\nBai 16 - Tong cac so: " + tong);

            // ================= Bài 17 =================
            List<Student> students = new List<Student>()
            {
                new Student{Name="An", Score=8},
                new Student{Name="Binh", Score=6},
                new Student{Name="Chi", Score=9},
                new Student{Name="Dung", Score=7}
            };

            double trungBinh = students.Average(s => s.Score);

            Console.WriteLine("\nBai 17 - Diem trung binh: " + trungBinh);

            // ================= Bài 18 =================
            var nhom = students.GroupBy(s =>
                s.Score >= 8 ? "Gioi" :
                s.Score >= 6 ? "Kha" : "Trung binh");

            Console.WriteLine("\nBai 18 - Nhom sinh vien:");

            foreach (var group in nhom)
            {
                Console.WriteLine(group.Key);
                foreach (var s in group)
                    Console.WriteLine("   " + s.Name + " - " + s.Score);
            }

            // ================= Bài 19 =================
            List<int> list2 = new List<int> { 1, 2, 2, 3, 3, 3, 4, 4 };

            var nhieuNhat = list2
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .First();

            Console.WriteLine("\nBai 19 - So xuat hien nhieu nhat: " + nhieuNhat.Key);

            // ================= Bài 20 =================
            var top3 = students
                .OrderByDescending(s => s.Score)
                .Take(3);

            Console.WriteLine("\nBai 20 - Top 3 sinh vien diem cao:");

            foreach (var s in top3)
                Console.WriteLine(s.Name + " - " + s.Score);
        }
    }
}