using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Lab3 
{
    internal class Program
    {

        static void Main(string[] args)
        {

            
            bool exit = false;  
            while (!exit)
            {
                Console.WriteLine("\tГлавное меню\n1. Угадайка\n2. Об авторе\n3. Сортировка массива\n4. Выход");
                Console.Write("Выберите команду: ");
                int choose = ChoosingCase();
                switch (choose)
                {
                    case 1:
                        C1();
                        break;
                    case 2:
                        C2();
                        break;
                    case 3:
                        C3();
                        break;
                    case 4:
                        exit = C4();
                        break;
                    default:
                        Console.WriteLine("Нет такой команды");
                        break;
                }
            }
            Console.WriteLine("Я закончил свою работу. Нажмите любую кнопку, чтобы закрыть программу");
        }
        public static void C1()
        {
            Console.WriteLine("Отгадай число");
            double a = ValueA();
            double b = ValueB(a);
            double rs = Otvet(a, b);
            Game(rs);
        }
        public static void C2()
        {
            Console.WriteLine("\nСтудент:\tСафаров Ильнур Ринатович\nГруппа:\t6106-090301D\n");
        }
        public static void C3()
        {
            int n;
            Console.Write("Введите размер массива: ");
            n = ProverkaInt();
            Random rnd = new Random();
            int[] a = new int[n];
            for (int q = 0; q < a.Length; q++)
            {
                a[q] = rnd.Next(-20, 21);
            }
            int[] b = CopyM(a);
            int[] c = CopyM(a);

            Stopwatch timesh = new Stopwatch();
            timesh.Start();
            ShellSort(b);
            timesh.Stop();
            TimeSpan sh = timesh.Elapsed;

            Stopwatch timech = new Stopwatch();
            timech.Start();
            SelectoinSort(c);
            timech.Stop();
            TimeSpan ch = timech.Elapsed;

            printM(a);
            Console.Write("Сортировка Шелла: ");
            printM(b);
            Console.Write("Сортировка выбором: ");
            printM(c);
            if (sh.TotalMilliseconds < ch.TotalMilliseconds)
            {
                Console.WriteLine($"Сортировка Шелла быстрее: {sh.TotalMilliseconds} мс < {ch.TotalMilliseconds} мс");
            }
            else if (sh > ch)
            {
                Console.WriteLine($"Сортировка выбором быстрее: {sh.TotalMilliseconds} мс > {ch.TotalMilliseconds} мс");
            }
            else
            {
                Console.WriteLine($"Оба метода сортировки сработали за одно время: {sh.TotalMilliseconds} мс = {ch.TotalMilliseconds} мс");
            }
        }
        public static bool C4()
        {
            bool con = true;
            while (con)
            {
                Console.Write("Подтвердите выход(н/д): ");
                string ch = Console.ReadLine();
                if (ch == "д")
                {
                    return true;
                }
                else if (ch == "н")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Произошла ошибка. Введите \"д\" или \"н\"");
                }
            }
            return false;
        }

        public static int ChoosingCase()
        {
            int choose;
            while (!int.TryParse(Console.ReadLine(), out choose))
            {
                Console.Write("Введено не число. Повторите попытку ввода команды: ");
            }
            return choose;
        }

        public static double ValueA()
        {
            Console.Write("Введите градусную меру(число a): ");
            double a;
            while (!double.TryParse(Console.ReadLine(), out a) || Math.Cos(a) <= 0)
            {
                if (Math.Cos(a) == 0)
                {
                    Console.Write("Нельзя делить на 0. Введите другое число: ");
                }
                else if (Math.Cos(a) <= 0)
                {
                    Console.Write("Аргумент логарифма не может быть отрицательным. Введите другое число: ");
                }
                else
                {
                    Console.Write("Некорректный ввод. Введите число: ");
                }
            }
            return a;
        }

        public static double ValueB(double a)
        {
            Console.Write("Введите число b: ");
            double b;
            while (!double.TryParse(Console.ReadLine(), out b) || (b - Math.Sin(a)) < 0 || b < 0 || b == 1)
            {
                if ((b - Math.Sin(a)) < 0)
                {
                    Console.Write("Число под корнем не может быть отрицательным. Введите другое число: ");
                }
                else if (b < 0)
                {
                    Console.WriteLine("Основание логарифма не может быть отрицательным. Введите другое число: ");
                }
                else if (b == 1)
                {
                    Console.Write("Осноание логарифма не может быть равно 1. Введите другое число: ");
                }
            }
            return b;
        }

        public static double Otvet(double a, double b)
        {
            Console.Write("Отгадай загаданное число: ");
            return (double)Math.Round(Math.Log(Math.Sqrt(b - Math.Sin(a)) / Math.Pow(Math.Cos(a), 3), b), 2);
        }
        public static void Game(double rs)
        {
            int c = 3;
            while (c > 0)
            {
                double i;
                while (!double.TryParse(Console.ReadLine(), out i))
                {
                    Console.Write("Возникла ошибка. Введите число: ");
                }
                if (rs == i)
                {
                    Console.WriteLine("Победа! Ты угадал!\n");
                    return;
                }
                else
                {
                    c--;
                    if (c > 0)
                    {
                        Console.WriteLine($"Не угадал. У тебя осталось {c} попыток");
                    }
                    else
                    {
                        Console.WriteLine($"Попытки закончились. Правильный ответ = {rs}");
                    }
                }
            }
        }
        public static void printM(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10.");
                return;
            }
            Console.Write("Массив = ");
            foreach (int l in arr)
            {
                Console.Write(l + " ");
            }
            Console.WriteLine();
        }
        public static int[] CopyM(int[] sad)
        {
            int[] copy = new int[sad.Length];
            for (int i = 0; i < sad.Length; i++)
            {
                copy[i] = sad[i];
            }
            return copy;
        }
        public static int ProverkaInt()
        {
            int pop;
            while (!int.TryParse(Console.ReadLine(), out pop) || pop <= 0)
            {
                Console.Write("Некорректный ввод. Введите число: ");
            }
            return pop;
        }
        public static int[] ShellSort(int[] b)
        {
            for (int temp = b.Length / 2; temp > 0; temp /= 2)
            {
                for (int i = temp; i < b.Length; i++)
                {
                    int j = i - temp;
                    int num = b[i];

                    while (j >= 0 && b[j] > num)
                    {
                        b[j + temp] = b[j];
                        j -= temp;
                    }

                    b[j + temp] = num;
                }
            }
            return b;
        }
        public static int[] SelectoinSort(int[] c)
        {
            for (int i = 0; i < c.Length - 1; i++)
            {
                int min = i;
                for (int p = i + 1; p < c.Length; p++)
                {
                    if (c[p] < c[min])
                    {
                        min = p;
                    }
                }
                if (min != i)
                {
                    int temp = c[i];
                    c[i] = c[min];
                    c[min] = temp;
                }
            }
            return c;
        }
    }
}
