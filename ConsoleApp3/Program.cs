using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
       

        static void Main(string[] args)
        {
            ////1
            DateTime today = DateTime.Now;

            //Console.WriteLine(today.ToString("dddd, dd MMMM y"));

            ////2

            //Console.WriteLine("Ваш рік народження: ");
            //int year = int.Parse(Console.ReadLine());
            //Console.WriteLine("Ваш місяць народження: ");
            //int month = int.Parse(Console.ReadLine());
            //Console.WriteLine("Ваш день народження: ");
            //int day = int.Parse(Console.ReadLine());

            //DateTime birthday = new DateTime(year, month, day);
            

            //int age = today.Year - birthday.Year;

            //if (birthday > today.AddYears(-age))
            //{
            //    age--;
            //}

            //Console.WriteLine("Вам стільки років: " + age);

            ////3 

            //DateTime day = new DateTime(2011, 1, 08);// це мабуть можна було і через інт зробить але цікава було різниця
            //DateTime now = DateTime.Now;
            //    now = now.AddDays(1800);
            //    now = now.AddSeconds(900000);
            //    now = now.AddDays(1800);

            //TimeSpan difference = now - day;
            //Console.WriteLine();

            //4

            Console.WriteLine("Ваш рік народження: ");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine("Ваш місяць народження: ");
            int month = int.Parse(Console.ReadLine());
            Console.WriteLine("Ваш день народження: ");
            int day = int.Parse(Console.ReadLine());

            DateTime date = new DateTime(year, month, day);
            Console.WriteLine("Це був день тижня: " + date.DayOfWeek);

           

        }
    }
}
