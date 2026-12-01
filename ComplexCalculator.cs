using System;
using System.Collections.Generic;
using System.Globalization;

/// <summary>
/// Комплексное число z = a + bi.
/// Реализует задачи 1–24 технического задания: поля, конструктор, свойства,
/// вывод, арифметика, модуль, аргумент, сопряжённое, степень, равенство, операторы.
/// </summary>
class ComplexNumber : IEquatable<ComplexNumber>
{
    // Точность сравнения чисел (до 9 знаков после запятой)
    private const int Precision = 9;

    // Задачи 2, 3: поля
    private double real;
    private double imaginary;

    // Задача 5: свойства
    public double Real
    {
        get { return real; }
        set { real = CheckFinite(value); }
    }

    public double Imaginary
    {
        get { return imaginary; }
        set { imaginary = CheckFinite(value); }
    }

    // Задача 4: конструктор
    public ComplexNumber(double real, double imaginary)
    {
        this.real = CheckFinite(real);
        this.imaginary = CheckFinite(imaginary);
    }

    // Защита от NaN и бесконечности (в том числе при переполнении результата)
    private static double CheckFinite(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            throw new OverflowException("Число слишком велико или не определено.");
        return value;
    }

    // ---------- Вывод ----------

    private static string Fmt(double x)
    {
        string s = x.ToString("0.######", CultureInfo.InvariantCulture);
        return s == "-0" ? "0" : s;
    }

    // Задача 6
    public void Display()
    {
        Console.WriteLine(this);
    }

    public override string ToString()
    {
        string sign = imaginary >= 0 ? "+" : "-";
        return $"{Fmt(real)} {sign} {Fmt(Math.Abs(imaginary))}i";
    }

    // ---------- Арифметика (задачи 7–12) ----------

    public ComplexNumber Add(ComplexNumber other)
    {
        return new ComplexNumber(real + other.real, imaginary + other.imaginary);
    }

    public ComplexNumber Subtract(ComplexNumber other)
    {
        return new ComplexNumber(real - other.real, imaginary - other.imaginary);
    }

    public ComplexNumber Multiply(ComplexNumber other)
    {
        return new ComplexNumber(
            real * other.real - imaginary * other.imaginary,
            real * other.imaginary + imaginary * other.real);
    }

    public ComplexNumber Divide(ComplexNumber other)
    {
        double denominator = other.real * other.real + other.imaginary * other.imaginary;

        // Задача 11: проверка деления на комплексный ноль
        if (denominator == 0)
            throw new DivideByZeroException("Деление на комплексный ноль невозможно!");

        return new ComplexNumber(
            (real * other.real + imaginary * other.imaginary) / denominator,
            (imaginary * other.real - real * other.imaginary) / denominator);
    }

    // Задача 12: противоположное число
    public ComplexNumber Negate()
    {
        return new ComplexNumber(-real, -imaginary);
    }

    // ---------- Дополнительные операции (задачи 13–18) ----------

    // Задача 13: модуль (Math.Sqrt(a*a + b*b) без переполнения промежуточных значений)
    public double GetModule()
    {
        return Math.Sqrt(real * real + imaginary * imaginary);
    }

    // Задача 14: аргумент в радианах, от -π до π
    public double GetArgument()
    {
        if (real == 0 && imaginary == 0)
            throw new InvalidOperationException("Аргумент числа 0 не определён.");

        return Math.Atan2(imaginary, real);
    }

    // Задача 15: сопряжённое
    public ComplexNumber GetConjugate()
    {
        return new ComplexNumber(real, -imaginary);
    }

    // Задача 16: квадрат
    public ComplexNumber Square()
    {
        return Multiply(this);
    }

    // Задача 17: целая степень (быстрое возведение; отрицательная степень = 1 / z^n)
    public ComplexNumber Pow(int exponent)
    {
        bool negative = exponent < 0;
        long n = Math.Abs((long)exponent);

        ComplexNumber result = new ComplexNumber(1, 0);
        ComplexNumber baseValue = this;

        while (n > 0)
        {
            if ((n & 1) == 1)
                result = result.Multiply(baseValue);

            n >>= 1;

            if (n > 0)
                baseValue = baseValue.Square();
        }

        return negative ? new ComplexNumber(1, 0).Divide(result) : result;
    }

    // Задача 18: равенство (с точностью до Precision знаков)
    public bool Equals(ComplexNumber other)
    {
        if (other is null) return false;

        return Math.Round(real, Precision) == Math.Round(other.real, Precision)
            && Math.Round(imaginary, Precision) == Math.Round(other.imaginary, Precision);
    }

    public override bool Equals(object obj) => Equals(obj as ComplexNumber);

    public override int GetHashCode()
    {
        // "+ 0.0" превращает -0.0 в 0.0, чтобы равные числа давали одинаковый хеш
        return HashCode.Combine(
            Math.Round(real, Precision) + 0.0,
            Math.Round(imaginary, Precision) + 0.0);
    }

    // ---------- Перегрузка операторов (задачи 19–24) ----------

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b) => a.Add(b);
    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b) => a.Subtract(b);
    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b) => a.Multiply(b);
    public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b) => a.Divide(b);
    public static ComplexNumber operator -(ComplexNumber a) => a.Negate();

    public static bool operator ==(ComplexNumber a, ComplexNumber b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(ComplexNumber a, ComplexNumber b) => !(a == b);
}

class Program
{
    // Задача 29: история операций
    static readonly List<string> history = new List<string>();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool again = true;

        while (again)
        {
            Console.WriteLine("================================");
            Console.WriteLine("     КОМПЛЕКСНЫЙ КАЛЬКУЛЯТОР");
            Console.WriteLine("================================");
            Console.WriteLine();

            Console.WriteLine("Первое число:");
            ComplexNumber z1 = ReadComplex();

            Console.WriteLine();
            Console.WriteLine("Второе число:");
            ComplexNumber z2 = ReadComplex();

            Console.WriteLine();
            ShowMenu();
            int choice = ReadInt("Ваш выбор: ", 0, 12);
            Console.WriteLine();

            if (choice == 0)
                break;

            try
            {
                Execute(choice, z1, z2);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: результат слишком велик для типа double.");
            }

            Console.WriteLine();
            again = AskYesNo("Продолжить работу? (Да / Нет): ");
            Console.WriteLine();
        }

        Console.WriteLine("До свидания!");
    }

    static void ShowMenu()
    {
        Console.WriteLine("ВЫБЕРИТЕ ОПЕРАЦИЮ:");
        Console.WriteLine();
        Console.WriteLine("1. Сложение");
        Console.WriteLine("2. Вычитание");
        Console.WriteLine("3. Умножение");
        Console.WriteLine("4. Деление");
        Console.WriteLine("5. Модуль (первого числа)");
        Console.WriteLine("6. Сопряженное число (первого)");
        Console.WriteLine("7. Противоположное число (первого)");
        Console.WriteLine("8. Аргумент (первого числа)");
        Console.WriteLine("9. Квадрат (первого числа)");
        Console.WriteLine("10. Степень (первого числа)");
        Console.WriteLine("11. Проверка равенства двух чисел");
        Console.WriteLine("12. История операций");
        Console.WriteLine("0. Выход");
        Console.WriteLine();
    }

    static void Execute(int choice, ComplexNumber z1, ComplexNumber z2)
    {
        Console.WriteLine("Результат:");

        switch (choice)
        {
            case 1:
                Print($"({z1}) + ({z2})", z1 + z2);
                break;

            case 2:
                Print($"({z1}) - ({z2})", z1 - z2);
                break;

            case 3:
                Print($"({z1}) * ({z2})", z1 * z2);
                break;

            case 4:
                Print($"({z1}) / ({z2})", z1 / z2);
                break;

            case 5:
                PrintValue($"|{z1}|", z1.GetModule().ToString("0.######", CultureInfo.InvariantCulture));
                break;

            case 6:
                Print($"Сопряженное к ({z1})", z1.GetConjugate());
                break;

            case 7:
                Print($"Противоположное к ({z1})", -z1);
                break;

            case 8:
            {
                double arg = z1.GetArgument();
                double deg = arg * 180.0 / Math.PI;
                PrintValue($"arg({z1})",
                    $"{arg.ToString("0.######", CultureInfo.InvariantCulture)} рад " +
                    $"({deg.ToString("0.####", CultureInfo.InvariantCulture)}°)");
                break;
            }

            case 9:
                Print($"({z1})^2", z1.Square());
                break;

            case 10:
            {
                int exp = ReadInt("Введите целую степень (от -100 до 100): ", -100, 100);
                Print($"({z1})^{exp}", z1.Pow(exp));
                break;
            }

            case 11:
                PrintValue($"({z1}) и ({z2})", z1 == z2 ? "равны" : "не равны");
                break;

            case 12:
                ShowHistory();
                break;
        }
    }

    static void Print(string expression, ComplexNumber result)
    {
        PrintValue(expression, result.ToString());
    }

    static void PrintValue(string expression, string value)
    {
        string line = $"{expression} = {value}";
        Console.WriteLine(line);
        history.Add(line);
    }

    static void ShowHistory()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("История пуста.");
            return;
        }

        Console.WriteLine("История операций:");
        for (int i = 0; i < history.Count; i++)
            Console.WriteLine($"{i + 1}. {history[i]}");
    }

    // ---------- Ввод с проверкой (задачи 25, 26, 30) ----------

    static ComplexNumber ReadComplex()
    {
        double real = ReadDouble("Real = ");
        double imaginary = ReadDouble("Imaginary = ");
        return new ComplexNumber(real, imaginary);
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && !double.IsNaN(value) && !double.IsInfinity(value))
                return value;

            Console.WriteLine("Ошибка: введите число (например, 3 или -2.5).");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }

    static bool AskYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "да" || input == "д" || input == "yes" || input == "y")
                return true;
            if (input == "нет" || input == "н" || input == "no" || input == "n")
                return false;

            Console.WriteLine("Введите «Да» или «Нет».");
        }
    }
}
