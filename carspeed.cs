using System;

public class SpeedChecker
{
    public static void Main(string[] args)
    {
        // กำหนดการเข้ารหัสเพื่อรองรับภาษาไทย
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- โปรแกรมตรวจสอบความเร็ว ---");
        Console.Write("กรุณากรอกความเร็ว (ตัวเลข): ");

        string input = Console.ReadLine();
        int speed;

        // 1. ตรวจสอบว่าผู้ใช้กรอกตัวเลขหรือไม่
        if (int.TryParse(input, out speed))
        {
            // 2. ใช้โครงสร้าง if-else if-else เพื่อตรวจสอบเงื่อนไขความเร็ว
            if (speed < 40)
            {
                Console.WriteLine("ช้าเกินไป");
            }
            else if (speed >= 40 && speed <= 79) 
            {
                Console.WriteLine(" ความเร็วปกติ");
            }
            else if (speed >= 80 && speed <= 119) 
            {
                Console.WriteLine(" เร็วควรระวัง");
            }
            else 
            {
                Console.WriteLine(" อันตราย เกินกำหนด");
            }
        }
        else
        {
            
            Console.WriteLine(" ข้อผิดพลาด: กรุณากรอกเฉพาะตัวเลขเท่านั้น");
        }

        Console.ReadKey();
    }
}