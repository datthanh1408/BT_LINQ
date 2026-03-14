using System;
using System.Collections.Generic;
using System.Linq;
          //Võ Văn Thành Đạt-2415053122204-225LTC#01
namespace BT_LINQ_8_14
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
          
            // Danh sách sinh viên
            List<Student> students = new List<Student>()
            {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };

            // ================= Bài 8 =================
            var svGioi = students.Where(s => s.Score >= 8);
            Console.WriteLine("Bai 8 - Sinh vien diem >= 8:");
            foreach (var s in svGioi)
                Console.WriteLine(s.Name + " - " + s.Score);

            // ================= Bài 9 =================
            var danhSachTen = students.Select(s => s.Name);
            Console.WriteLine("\nBai 9 - Danh sach ten sinh vien:");
            foreach (var ten in danhSachTen)
                Console.Write(ten + " ");

            // ================= Bài 10 =================
            var sapXepDiem = students.OrderByDescending(s => s.Score);
            Console.WriteLine("\n\nBai 10 - Sap xep sinh vien theo diem giam dan:");
            foreach (var s in sapXepDiem)
                Console.WriteLine(s.Name + " - " + s.Score);

            // ================= Bài 11 =================
            var svCaoNhat = students.OrderByDescending(s => s.Score).First();
            Console.WriteLine("\nBai 11 - Sinh vien diem cao nhat:");
            Console.WriteLine(svCaoNhat.Name + " - " + svCaoNhat.Score);

            // ================= Bài 12 =================
            int soLuongDat = students.Count(s => s.Score >= 7);
            Console.WriteLine("\nBai 12 - So sinh vien diem >= 7: " + soLuongDat);

            // ================= Bài 13 =================
            var svDauTien = students.FirstOrDefault(s => s.Score > 7);
            Console.WriteLine("\nBai 13 - Sinh vien dau tien diem > 7:");
            Console.WriteLine(svDauTien.Name + " - " + svDauTien.Score);

            // ================= Bài 14 =================
            bool coSinhVienRot = students.Any(s => s.Score < 5);
            Console.WriteLine("\nBai 14 - Co sinh vien rot khong: " + coSinhVienRot);
        }
    }
}