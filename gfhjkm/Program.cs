using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gfhjkm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите пароль: ");
            string password = Console.ReadLine();
            Console.WriteLine("Проверка пароля");
            Console.WriteLine($"Длина не менее 8 символов: {kolvo(password)}");
            Console.WriteLine($"Наличие цифр: {chiclo(password)}");
            Console.WriteLine($"Наличие заглавных букв: {bolbekva(password)}");
            if (finish(password))
            {
                Console.WriteLine("Пароль надежный");
            }
            else { Console.WriteLine("Пароль ненадежный"); }
        }
        static bool kolvo(string parol)
        {
            return parol.Length >= 8;
        }
        static bool chiclo(string parol)
        {
            foreach (char c in parol)
            {
                if (char.IsDigit(c))
                { return true; }

            }
            return false;
        }
        static bool bolbekva(string parol)
        {
            foreach (char c in parol)
            {
                if (char.IsUpper(c))
                    return true;

            }
            return false;
        }
        static bool finish(string parol)
        {
            if (chiclo(parol) == true && bolbekva(parol) == true && kolvo(parol) == true)
                return true;
            return false;
        }
    }
}
    

