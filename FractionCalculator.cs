using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>
/// Обыкновенная дробь. Поля хранятся как long, все операции проверяются на переполнение.
/// Конструктор НЕ сокращает дробь автоматически (чтобы метод Simplify() был наглядным),
/// но результаты арифметических операций возвращаются уже сокращёнными.
/// </summary>
class Fraction : IEquatable<Fraction>
{
    private long numerator;
    private long denominator;

    public long Numerator => numerator;
    public long Denominator => denominator;

    public Fraction(long numerator, long denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        // Знак всегда хранится в числителе
        if (denominator < 0)
        {
            numerator = checked(-numerator);
            denominator = checked(-denominator);
        }

        this.numerator = numerator;
        this.denominator = denominator;
    }

    private static long GCD(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    /// <summary>Сокращает дробь до несократимого вида.</summary>
    public void Simplify()
    {
        long gcd = GCD(numerator, denominator);

        if (gcd > 1)
        {
            numerator /= gcd;
            denominator /= gcd;
        }
    }

    private static Fraction Create(long n, long d)
    {
        Fraction result = new Fraction(n, d);
        result.Simplify();
        return result;
    }

    public Fraction Add(Fraction other)
    {
        return Create(
            checked(numerator * other.denominator + other.numerator * denominator),
            checked(denominator * other.denominator));
    }

    public Fraction Subtract(Fraction other)
    {
        return Create(
            checked(numerator * other.denominator - other.numerator * denominator),
            checked(denominator * other.denominator));
    }

    public Fraction Multiply(Fraction other)
    {
        return Create(
            checked(numerator * other.numerator),
            checked(denominator * other.denominator));
    }

    public Fraction Divide(Fraction other)
    {
        if (other.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");

        return Create(
            checked(numerator * other.denominator),
            checked(denominator * other.numerator));
    }

    /// <summary>Возвращает -1, 0 или 1.</summary>
    public int Compare(Fraction other)
    {
        // BigInteger исключает переполнение при перекрёстном умножении
        BigInteger left = (BigInteger)numerator * other.denominator;
        BigInteger right = (BigInteger)other.numerator * denominator;

        return left.CompareTo(right);
    }

    /// <summary>Обратная дробь (перевёрнутая).</summary>
    public Fraction Reciprocal()
    {
        if (numerator == 0)
            throw new DivideByZeroException("У нуля нет обратной дроби!");

        return Create(denominator, numerator);
    }

    /// <summary>Возведение в целую степень (в том числе отрицательную).</summary>
    public Fraction Pow(int exponent)
    {
        if (exponent < 0)
            return Reciprocal().Pow(-exponent);

        long n = 1;
        long d = 1;

        for (int i = 0; i < exponent; i++)
        {
            n = checked(n * numerator);
            d = checked(d * denominator);
        }

        return Create(n, d);
    }

    public bool IsProper => Math.Abs(numerator) < denominator;

    public double ToDecimal() => (double)numerator / denominator;

    public string ToMixedNumber()
    {
        long whole = numerator / denominator;
        long remainder = Math.Abs(numerator % denominator);

        if (remainder == 0)
            return whole.ToString();

        if (whole == 0)
            return $"{numerator}/{denominator}";

        return $"{whole} {remainder}/{denominator}";
    }

    public override string ToString() => $"{numerator}/{denominator}";

    // ---------- Сравнение на равенство ----------

    private Fraction Reduced()
    {
        Fraction copy = new Fraction(numerator, denominator);
        copy.Simplify();
        return copy;
    }

    public bool Equals(Fraction other)
    {
        if (other is null) return false;
        return Compare(other) == 0;
    }

    public override bool Equals(object obj) => Equals(obj as Fraction);

    public override int GetHashCode()
    {
        Fraction r = Reduced();
        return HashCode.Combine(r.numerator, r.denominator);
    }

    // ---------- Перегрузка операторов ----------

    public static Fraction operator +(Fraction a, Fraction b) => a.Add(b);
    public static Fraction operator -(Fraction a, Fraction b) => a.Subtract(b);
    public static Fraction operator *(Fraction a, Fraction b) => a.Multiply(b);
    public static Fraction operator /(Fraction a, Fraction b) => a.Divide(b);

    public static bool operator ==(Fraction a, Fraction b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(Fraction a, Fraction b) => !(a == b);

    public static bool operator <(Fraction a, Fraction b) => a.Compare(b) < 0;
    public static bool operator >(Fraction a, Fraction b) => a.Compare(b) > 0;
}

class Program
{
    static readonly List<string> history = new List<string>();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool again;

        do
        {
            Console.WriteLine("================================");
            Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
            Console.WriteLine("================================");
            Console.WriteLine();

            Console.WriteLine("Введите первую дробь:");
            Fraction first = ReadFraction();

            Console.WriteLine();
            Console.WriteLine("Введите вторую дробь:");
            Fraction second = ReadFraction();

            Console.WriteLine();
            ShowMenu();
            int choice = ReadInt("Ваш выбор: ", 0, 10);
            Console.WriteLine();

            try
            {
                Execute(choice, first, second);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: числа слишком большие, результат не помещается в тип long.");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.WriteLine();
            again = AskYesNo("Продолжить работу? (Да / Нет): ");
            Console.WriteLine();

        } while (again);

        Console.WriteLine("До свидания!");
    }

    static void ShowMenu()
    {
        Console.WriteLine("Выберите операцию:");
        Console.WriteLine("1. Сложение");
        Console.WriteLine("2. Вычитание");
        Console.WriteLine("3. Умножение");
        Console.WriteLine("4. Деление");
        Console.WriteLine("5. Сравнение");
        Console.WriteLine("6. Сокращение (первой дроби)");
        Console.WriteLine("7. Возведение первой дроби в степень");
        Console.WriteLine("8. Обратная дробь (для первой дроби)");
        Console.WriteLine("9. Информация о первой дроби");
        Console.WriteLine("10. Показать историю вычислений");
        Console.WriteLine("0. Только выйти из меню (без вычисления)");
        Console.WriteLine();
    }

    static void Execute(int choice, Fraction a, Fraction b)
    {
        Console.WriteLine("Результат:");

        switch (choice)
        {
            case 0:
                Console.WriteLine("Вычисление пропущено.");
                break;

            case 1:
            {
                Fraction r = a + b;
                Report($"{a} + {b} = {r}", r);
                break;
            }
            case 2:
            {
                Fraction r = a - b;
                Report($"{a} - {b} = {r}", r);
                break;
            }
            case 3:
            {
                Fraction r = a * b;
                Report($"{a} × {b} = {r}", r);
                break;
            }
            case 4:
            {
                Fraction r = a / b;
                Report($"{a} ÷ {b} = {r}", r);
                break;
            }
            case 5:
            {
                string sign = a > b ? ">" : a < b ? "<" : "=";
                string line = $"{a} {sign} {b}";
                Console.WriteLine(line);
                history.Add(line);
                break;
            }
            case 6:
            {
                Fraction r = new Fraction(a.Numerator, a.Denominator);
                r.Simplify();
                Report($"{a} = {r}", r);
                break;
            }
            case 7:
            {
                int exp = ReadInt("Введите степень (от -20 до 20): ", -20, 20);
                Fraction r = a.Pow(exp);
                Report($"({a})^{exp} = {r}", r);
                break;
            }
            case 8:
            {
                Fraction r = a.Reciprocal();
                Report($"Обратная к {a} = {r}", r);
                break;
            }
            case 9:
            {
                Console.WriteLine($"Дробь: {a}");
                Console.WriteLine($"Вид: {(a.IsProper ? "правильная" : "неправильная")}");
                Console.WriteLine($"Смешанное число: {a.ToMixedNumber()}");
                Console.WriteLine($"Десятичная дробь: {a.ToDecimal():0.######}");
                history.Add($"Информация о {a}: {(a.IsProper ? "правильная" : "неправильная")}, {a.ToMixedNumber()}");
                break;
            }
            case 10:
                ShowHistory();
                break;
        }
    }

    // Выводит результат, смешанное число (если нужно) и десятичный вид; пишет в историю
    static void Report(string line, Fraction result)
    {
        Console.WriteLine(line);

        if (!result.IsProper && result.Denominator != 1)
            Console.WriteLine($"Смешанное число: {result.ToMixedNumber()}");

        Console.WriteLine($"Десятичная дробь: {result.ToDecimal():0.######}");

        history.Add(line);
    }

    static void ShowHistory()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("История пуста.");
            return;
        }

        Console.WriteLine("История вычислений:");
        for (int i = 0; i < history.Count; i++)
            Console.WriteLine($"{i + 1}. {history[i]}");
    }

    // ---------- Ввод с проверкой ----------

    static Fraction ReadFraction()
    {
        long numerator = ReadLong("Числитель: ");
        long denominator;

        while (true)
        {
            denominator = ReadLong("Знаменатель: ");
            if (denominator != 0) break;
            Console.WriteLine("Знаменатель не может быть равен нулю. Повторите ввод.");
        }

        try
        {
            return new Fraction(numerator, denominator);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Слишком большое число. Повторите ввод дроби.");
            return ReadFraction();
        }
    }

    static long ReadLong(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (long.TryParse(input, out long value))
                return value;

            Console.WriteLine("Ошибка: введите целое число.");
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
