using System;
using System.Collections.Generic;
using System.IO;

//برای نمایش خروجی ها 

namespace ClubShoghZendegi
{
    public class CommonOutputText
    {
        private static string MainHeading //for main appliction
        {
            get
            {
                string heading = "Club Members App ShoghZendegi";
                return $"{heading} - {Environment.NewLine}{new string('-', heading.Length)}";
            }
        }
        //برای برگرداندن نمایی از ثبت نام کاربر
        private static string RegisteratianHeading
        {
            get
            {
                string heading = "Register";
                return $"{heading} - {Environment.NewLine}{new string('-', heading.Length)}";
            }
        }
        //برای برگرداندن نمایی از login نام کاربر
        private static string LoginHeading
        {
            get
            {
                string heading = "Login";
                return $"{heading} - {Environment.NewLine}{new string('-', heading.Length)}";
            }
        }

        public static void WriteLineMainHeading()
        {
            Console.Clear();
            Console.WriteLine(MainHeading);
            Console.WriteLine();
            Console.WriteLine();
        }
        public static void WriteLineRegisteratiaHeading()
        {
            Console.Clear();
            Console.WriteLine(RegisteratianHeading);
            Console.WriteLine();
            Console.WriteLine();
        }
        public static void WriteLineLoginHeading()
        {
            Console.Clear();
            Console.WriteLine(RegisteratianHeading);
            Console.WriteLine();
            Console.WriteLine();
        }
        
    }
    
}

