// GiaiThuaInput.cs
using System;

public class GiaiThuaInput
{
    // Phuong thuc tinh giai thua
    public static long TinhGiaiThua(int n)
    {
        if (n < 0) return 0;
        if (n == 0 || n == 1) return 1;

        long ketQua = 1;
        for (int i = 2; i <= n; i++)
        {
            ketQua *= i;
        }
        return ketQua;
    }

    public static void Main(string[] args)
    {
        Console.Write("Nhap mot so nguyen duong: ");

        string input = Console.ReadLine();

        // Co gang chuyen doi chuoi sang so nguyen (Xu ly loi nhap lieu an toan)
        if (int.TryParse(input, out int soNhap))
        {
            // Tinh va in ket qua
            long ketQua = TinhGiaiThua(soNhap);

            if (ketQua == 0 && soNhap < 0)
            {
                Console.WriteLine("Giai thua cua so am khong xac dinh (tra ve 0 theo quy uoc).");
            }
            else
            {
                Console.WriteLine($"Giai thua cua {soNhap} la: {ketQua}");
            }
        }
        else
        {
            Console.WriteLine("Loi: Nhap lieu khong hop le. Vui long nhap so nguyen.");
        }
    }
}