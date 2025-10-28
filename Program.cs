using System;

<<<<<<< HEAD
class Program
{
    // Функція f(x)
    static double f(double x)
    {
        return x * x - 6; // приклад: x² - 4 = 0 → корінь x = ±2
    }

    // Пошук інтервалу локалізації коренів шляхом табулювання
    static void FindRootInterval(double start, double end, double step)
    {
        Console.WriteLine("\nТаблиця значень функції f(x):");
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"{"x",-10} {"f(x)",10}");
        Console.WriteLine("----------------------------------");

        double x1 = start;
        double f1 = f(x1);
        bool found = false;

        for (double x2 = start + step; x2 <= end; x2 += step)
        {
            double f2 = f(x2);
            Console.WriteLine($"{x1,-10:F3} {f1,10:F5}");

            // Перевірка зміни знаку
            if (f1 * f2 < 0)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine($" Знайдено інтервал локалізації кореня: [{x1:F3}; {x2:F3}]");
                found = true;
            }

            x1 = x2;
            f1 = f2;
        }

        Console.WriteLine($"{x1,-10:F3} {f1,10:F5}");
        Console.WriteLine("----------------------------------");

        if (!found)
        {
            Console.WriteLine(" На вказаному проміжку зміни знаку функції не знайдено.");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== ПОШУК ІНТЕРВАЛУ ЛОКАЛІЗАЦІЇ КОРЕНЯ ===");
        Console.Write("Введіть початок діапазону (наприклад, -5): ");
        double start = double.Parse(Console.ReadLine()!);

        Console.Write("Введіть кінець діапазону (наприклад, 9): ");
        double end = double.Parse(Console.ReadLine()!);

        Console.Write("Введіть крок табулювання (наприклад, 1): ");
        double step = double.Parse(Console.ReadLine()!);

        FindRootInterval(start, end, step);

        Console.WriteLine("\nРоботу завершено.");
    }
=======
namespace NonlinearEquationsSolver
{
    class Program
    {
        // Функція f(x)
        public static double f(double x)
        {
            return x * x - 4; // Приклад: f(x) = x^2 - 4
        }

        // Перша похідна функції f(x) для методу Ньютона
        public static double fp(double x, double D)
        {
            return (f(x + D) - f(x)) / D; // Чисельне обчислення першої похідної
        }

        // Друга похідна функції f(x) для методу Ньютона
        public static double f2p(double x, double D)
        {
            return (f(x + D) + f(x - D) - 2 * f(x)) / (D * D); // Чисельна три точкова формула
        }

        // Метод ділення навпіл
        public static void BisectionMethod(double a, double b, double Eps)
        {
            int Lich = 0;
            if (f(a) * f(b) > 0) // Перевіряємо, чи є корінь на інтервалі [a, b]
            {
                Console.WriteLine("На цьому iнтервалi немає кореня");
                return;
            }
            if (Math.Abs(f(a)) < Eps) // Перевіряємо, чи ліва межа не є коренем
            {
                Console.WriteLine($"x = {a}, Iтерацiї = {Lich}");
                return;
            }
            else if (Math.Abs(f(b)) < Eps) // Перевіряємо, чи права межа не є коренем
            {
                Console.WriteLine($"x = {b}, Iтерацiї = {Lich}");
                return;
            }
            else
            {
                while (Math.Abs(b - a) > Eps) // Цикл методу ділення навпіл
                {
                    double c = 0.5 * (a + b);
                    Lich++;
                    if (Math.Abs(f(c)) < Eps) // Перевіряємо, чи точка c не є коренем
                    {
                        Console.WriteLine($"x = {c}, Iтерацiї = {Lich}");
                        return;
                    }
                    else if (f(a) * f(c) < 0) b = c; // Звуження інтервалу пошуку кореня
                    else a = c;
                }
                Console.WriteLine($"x = {(a + b) / 2}, Iтерацiї = {Lich}");
            }
        }

        // Метод Ньютона
        public static void NewtonMethod(double a, double b, double Eps, int Kmax)
        {
            double D = Eps / 100.0; // Крок для чисельного обчислення похідних
            double x = b; // Надаємо змінній x значення b

            // Перевіряємо умову f(x) * f2p(x) < 0
            if (f(x) * f2p(x, D) < 0)
            {
                x = a; // Якщо умова виконується, присвоюємо x значення a
            }
            else if (f(x) * f2p(x, D) == 0)
            {
                Console.WriteLine("Збiжнiсть методу Ньютона не гарантується");
                return;
            }

            // Цикл для методу Ньютона
            for (int i = 1; i <= Kmax; i++)
            {
                double Dx = f(x) / fp(x, D); // Обчислюємо Dx = f(x) / fp(x)
                x = x - Dx; // Ітерація Ньютона

                if (Math.Abs(Dx) < Eps) // Перевіряємо умову точності
                {
                    Console.WriteLine($"Шукане наближене значення кореня x = {x}");
                    return;
                }
            }

            Console.WriteLine("Корiнь не знайдено за задану кiлькiсть iтерацiй");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Виберiть метод для розв'язання нелiнiйного рiвняння:");
            Console.WriteLine("1. Метод дiлення навпiл");
            Console.WriteLine("2. Метод Ньютона");
            int choice = Convert.ToInt32(Console.ReadLine());

            // Введення даних для обох методів
            Console.WriteLine("Введiть межi локалiзацiї кореня a, b:");
            double a = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введiть точнiсть обчислення кореня Eps:");
            double Eps = Convert.ToDouble(Console.ReadLine());

            if (choice == 1)
            {
                BisectionMethod(a, b, Eps);
            }
            else if (choice == 2)
            {
                Console.WriteLine("Введiть максимальну кiлькiсть iтерацiй Kmax:");
                int Kmax = Convert.ToInt32(Console.ReadLine());
                NewtonMethod(a, b, Eps, Kmax);
            }
            else
            {
                Console.WriteLine("Неправильний вибiр методу");
            }

            Console.ReadLine(); // Затримка перед закриттям програми
        }
    }
>>>>>>> 867f5405ca6701fa7844136f1dce16e140f64ce9
}
