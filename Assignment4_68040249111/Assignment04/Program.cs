
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04_StudentID
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("       SALES SUMMARY PROGRAM");
            Console.WriteLine("====================================");

            // รับข้อมูลยอดขาย
            Console.Write("Enter sales: ");
            string input = Console.ReadLine();

            // แยกข้อมูลด้วยเครื่องหมาย ,
            string[] salesData = input.Split(',');

            // สร้าง List เก็บยอดขายที่ถูกต้อง
            List<decimal> salesList = new List<decimal>();

            int invalidCount = 0;

            // ตรวจสอบข้อมูลแต่ละรายการ
            for (int i = 0; i < salesData.Length; i++)
            {
                string data = salesData[i].Trim();

                decimal amount;

                if (decimal.TryParse(data,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out amount) && amount > 0)
                {
                    salesList.Add(amount);
                }
                else
                {
                    Console.WriteLine("Invalid data: " + data);
                    invalidCount++;
                }
            }

            // ตรวจสอบว่ามียอดขายที่ถูกต้องหรือไม่
            if (salesList.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("====================================");
                return;
            }

            // คำนวณยอดขายรวม
            decimal total = 0;

            foreach (decimal sale in salesList)
            {
                total += sale;
            }

            // คำนวณค่าเฉลี่ย
            decimal average = total / salesList.Count;

            // หาค่าสูงสุดและค่าต่ำสุด
            decimal maximum = salesList[0];
            decimal minimum = salesList[0];

            foreach (decimal sale in salesList)
            {
                if (sale > maximum)
                {
                    maximum = sale;
                }

                if (sale < minimum)
                {
                    minimum = sale;
                }
            }

            // แสดงผลสรุปยอดขาย
            Console.WriteLine("------------ SALES SUMMARY ---------");

            Console.WriteLine("Valid records   : " + salesList.Count);
            Console.WriteLine("Invalid records : " + invalidCount);
            Console.WriteLine("Total sales     : " + total.ToString("F2"));
            Console.WriteLine("Average sales   : " + average.ToString("F2"));
            Console.WriteLine("Maximum sales   : " + maximum.ToString("F2"));
            Console.WriteLine("Minimum sales   : " + minimum.ToString("F2"));

            // แสดงข้อมูลต้นฉบับ
            Console.WriteLine("Original sales:");

            for (int i = 0; i < salesList.Count; i++)
            {
                Console.Write(salesList[i].ToString("F2"));

                if (i < salesList.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();

            // แปลง List เป็น Array
            decimal[] sortedSales = salesList.ToArray();

            // เรียงลำดับจากน้อยไปมาก แล้วกลับเป็นมากไปน้อย
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            // แสดงข้อมูลที่เรียงลำดับแล้ว
            Console.WriteLine("Sorted sales (Descending):");

            for (int i = 0; i < sortedSales.Length; i++)
            {
                Console.Write(sortedSales[i].ToString("F2"));

                if (i < sortedSales.Length - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();

            // รับจำนวนเงินที่ต้องการค้นหา
            Console.Write("Enter amount to search: ");

            string searchInput = Console.ReadLine().Trim();

            decimal searchAmount;

            if (decimal.TryParse(searchInput,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out searchAmount))
            {
                int foundCount = 0;

                // ค้นหาจำนวนเงินที่ตรงกัน
                foreach (decimal sale in salesList)
                {
                    if (sale == searchAmount)
                    {
                        foundCount++;
                    }
                }

                Console.WriteLine("Found: " + foundCount + " record(s)");
            }
            else
            {
                Console.WriteLine("Invalid search amount.");
            }

            Console.WriteLine("====================================");
        }
    }
}
