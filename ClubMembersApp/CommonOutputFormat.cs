using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace ClubShoghZendegi
{
    public enum FontThem
    {
        Deafult,
        Danger,
        Succec
    }
    public class CommonOutputFormat
    {
        public static void ChangeNamecColor(FontThem fontThem)
        {
            if (fontThem == FontThem.Danger)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (fontThem == FontThem.Succec)
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ResetColor();
            }
        }
    }
    
}

