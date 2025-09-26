using System;
namespace Totmyanin_ISP_232_lab_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            //1 - ничего
            //2 - void ShowWelcomeMessage()
            //3 - Метод вызовет ошибку компиляции
            //4 - void PrintNumber(int number)
            //5 - PrintMessage('Hello, World!')

            //Задание 2
            //void GreetUser(string name) 
            //{ 
            //    Console.WriteLine("Привет, " + name + "! Добро пожаловать в программу!");  
            //}
            //GreetUser("Тихон");

            //Задание 3
            //int AddNumbers(int a, int b)
            //{
            //    return a + b;
            //}
            //Console.WriteLine(AddNumbers(10, 11));

            //Задание 4
            //bool IsEven(int number)
            //{
            //    return number % 2 == 0;
            //}
            //Console.WriteLine(IsEven(8));
            //Console.WriteLine(IsEven(15));

            //Задание 5
            //int FindMax(int[] nums)
            //{
            //   int max = nums[0];
            //    for (int i = 1; i < nums.Length; i++)
            //    {
            //        if (nums[i] > max)
            //        {
            //           max = nums[i];
            //        }
            //    }
            //    return max;
            //}
            //int[] numbers = { 4, 8, 1, 15, 3 };
            //Console.WriteLine($"Максимальное значение: {FindMax(numbers)}");

            //Задание 6
            //double ConvertCelsiusToFahrenheit(double celsius)
            //{
            //    double fahrenheit = celsius * 9 / 5 + 32;
            //    return Math.Round(fahrenheit, 2);
            //}
            //Console.WriteLine($"0°C = {ConvertCelsiusToFahrenheit(0)}°F");

            //Задание 7
            //int CountVowels(string text)
            //{
            //    int c = 0;
            //    string b = "aeiou";
            //
            //    foreach (char i in text.ToLower())
            //    {
            //        if (b.Contains(i))
            //        {
            //            c++;
            //        }
            //    }
            //    return c;
            //}
            //Console.WriteLine($"Всего гласных: {CountVowels("Hello world!")}");

            //Задание 8
            //string GeneratePassword(int length)
            //{
            //    if (length <= 0)
            //        return "";
            //
            //    Random random = new Random();
            //    string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
            //    char[] password = new char[length];
            //
            //    for (int i = 0; i < length; i++)
            //    {
            //        password[i] = chars[random.Next(chars.Length)];
            //    }
            //
            //    return new string(password);
            //}
            //Console.WriteLine($"Пароль: {GeneratePassword(12)}");

            //Задание 9
            //static bool IsPalindrome(string a)
            //{
            //    bool res = true;
            //    int center = a.Length / 2;
            //    for (int i = 0; i < center; i++)
            //    {
            //        if (a[i] != a[a.Length - i - 1])
            //        {
            //            res = false;
            //            break;
            //        }
            //    }
            //    return res;
            //}
            //Console.WriteLine(IsPalindrome(Console.ReadLine()));

            //Задание 10
            //int[] ReverseArray(int[] a)
            //{
            //    if (a == null)
            //        return null;
            //
            //    int[] rev = new int[a.Length];
            //
            //    for (int i = 0; i < a.Length; i++)
            //    {
            //        rev[i] = a[a.Length - 1 - i];
            //    }
            //
            //    return rev;
            //}
            //int[] nums = { 1, 2, 3, 4, 5 };
            //int[] rev = ReverseArray(nums);
            //
            //Console.WriteLine(rev));

            //Задание 11
            //while (true)
            //{
            //    Console.WriteLine("Калькулятор");
            //    Console.WriteLine("1 - Сложение");
            //    Console.WriteLine("2 - Вычитание");
            //    Console.WriteLine("3 - Умножение");
            //    Console.WriteLine("4 - Деление");
            //    Console.WriteLine("5 - Выход");
            //    Console.Write("Выберите операцию: ");
            //    string ans = Console.ReadLine();
            //
            //    if (ans == "5") break;
            //
            //    switch (ans)
            //    {
            //        case "1":
            //            Console.Write("Введите первое число: ");
            //            double a_s = Convert.ToDouble(Console.ReadLine());
            //            Console.Write("Введите второе число: ");
            //            double b_s = Convert.ToDouble(Console.ReadLine());
            //            Console.WriteLine(sum(a_s, b_s));
            //            break;
            //        case "2":
            //            Console.Write("Введите первое число: ");
            //            double a_d = Convert.ToDouble(Console.ReadLine());
            //            Console.Write("Введите второе число: ");
            //            double b_d = Convert.ToDouble(Console.ReadLine());
            //            Console.WriteLine(dif(a_d, b_d));
            //            break;
            //        case "3":
            //            Console.Write("Введите первое число: ");
            //            double a_m = Convert.ToDouble(Console.ReadLine());
            //            Console.Write("Введите второе число: ");
            //            double b_m = Convert.ToDouble(Console.ReadLine());
            //            Console.WriteLine(mul(a_m, b_m));
            //            break;
            //        case "4":
            //            Console.Write("Введите первое число: ");
            //            double a_v = Convert.ToDouble(Console.ReadLine());
            //            Console.Write("Введите второе число: ");
            //            double b_v = Convert.ToDouble(Console.ReadLine());
            //            Console.WriteLine(div(a_v, b_v));
            //            break;
            //    }
            //    static double sum(double a, double b) { return a + b; }
            //    static double dif(double a, double b) { return a - b; }
            //    static double mul(double a, double b) { return a * b; }
            //    static double div(double a, double b) { return a / b; }
            //}
            //
            //Задание 12
            Console.Write("Введите число n: ");
            int n = Convert.ToInt32(Console.ReadLine());
            PrintPrimesUpTo(n);
            static bool IsPrime(int num)
            {
                if (num <= 1) return false;
                if (num == 2) return true;
                if (num % 2 == 0) return false;

                for (int i = 3; i <= Math.Sqrt(num); i += 2)
                {
                    if (num % i == 0)
                        return false;
                }

                return true;
            }

            static void PrintPrimesUpTo(int n)
            {
                Console.WriteLine($"Простые числа до {n}:");

                for (int i = 2; i <= n; i++)
                {
                    if (IsPrime(i))
                    {
                        Console.Write(i + " ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}