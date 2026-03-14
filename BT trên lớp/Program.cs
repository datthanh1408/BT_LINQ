using System;
using System.Collections.Generic;
using System.Linq;
    //Võ Văn Thành Đạt-2415053122204-225LTC#01

// Khai báo lớp sinh viên
class Student
{
    public int Id;          // mã sinh viên
    public string Name;     // tên sinh viên
    public int Age;         // tuổi
    public string Major;    // ngành học
    public double AvgScore; // điểm trung bình
    public int Year;        // năm học
}

class Program
{
    static void Main()
    {
        // ==============================
        // 1. Tạo danh sách sinh viên
        // ==============================

        List<Student> dsSV = new List<Student>();

        Random rd = new Random();

        string[] majors = { "Cong nghe so", "CNTT", "Ke toan", "Marketing" };

        // tạo 20 sinh viên ngẫu nhiên
        for (int i = 1; i <= 20; i++)
        {
            dsSV.Add(new Student
            {
                Id = 24150531+i+i+i,
                Name = "SV" + i  ,
                Age = rd.Next(18, 25),
                Major = majors[rd.Next(majors.Length)],
                AvgScore = Math.Round(rd.NextDouble() * 10, 2),
                Year = rd.Next(1, 5)
            });
        }

        // ==============================
        // 2. Hiển thị danh sách sinh viên
        // ==============================

        Console.WriteLine("===== DANH SACH SINH VIEN =====");

        foreach (var sv in dsSV)
        {
            Console.WriteLine("{0,-10} | {1,-4} | {2,-3} | {3,-12} | {4,-5} | Nam {5}",
                sv.Id,
                sv.Name,
                sv.Age,
                sv.Major,
                sv.AvgScore,
                sv.Year);
        }

        // ==============================
        // 3. Tìm sinh viên lớn tuổi nhất và nhỏ tuổi nhất
        // ==============================

        Console.WriteLine("\n===== MAX TUOI - MIN TUOI =====");

        var svMax = dsSV.OrderByDescending(sv => sv.Age).First();
        var svMin = dsSV.OrderBy(sv => sv.Age).First();

        Console.WriteLine("Sinh vien lon tuoi nhat: " + svMax.Name + " - " + svMax.Age);
        Console.WriteLine("Sinh vien nho tuoi nhat: " + svMin.Name + " - " + svMin.Age);

        // ==============================
        // 4. Kiểm tra có sinh viên thuộc Công nghệ số không
        // ==============================

        Console.WriteLine("\n===== KIEM TRA CONG NGHE SO =====");

        bool coSV = dsSV.Any(sv => sv.Major == "Cong nghe so");

        if (coSV)
            Console.WriteLine("Co sinh vien thuoc Cong nghe so");
        else
            Console.WriteLine("Khong co sinh vien Cong nghe so");

        // ==============================
        // 5. Lấy 10 sinh viên có điểm trung bình cao nhất
        // ==============================

        Console.WriteLine("\n===== TOP 10 DIEM CAO NHAT =====");

        var top10 = dsSV
                    .OrderByDescending(sv => sv.AvgScore)
                    .Take(10);

        foreach (var sv in top10)
        {
            Console.WriteLine(sv.Name + " - " + sv.AvgScore);
        }

        // ==============================
        // 6. Bỏ qua sinh viên năm cuối (năm 4)
        // ==============================

        Console.WriteLine("\n===== DANH SACH KHONG PHAI NAM CUOI =====");

        var dsConLai = dsSV.Where(sv => sv.Year != 4);

        foreach (var sv in dsConLai)
        {
            Console.WriteLine(sv.Name + " - Nam " + sv.Year);
        }

        Console.ReadKey();
    }
}