using System.Text;

namespace Lab1;

/// <summary>
/// Лабораторная работа №1. Чётный вариант (задачи 2, 4, 6, 8, 10 из каждого задания).
/// Все решения собраны в одном классе.
/// </summary>
public static class Lab1Tasks
{
    /// <summary>1.2. Сумма двух последних цифр числа.</summary>
    public static int SumLastNums(int x)
    {
        int lastDigit = Math.Abs(x % 10);
        int previousDigit = Math.Abs((x / 10) % 10);
        return lastDigit + previousDigit;
    }

    /// <summary>1.4. Является ли число положительным.</summary>
    public static bool IsPositive(int x) => x > 0;

    /// <summary>1.6. Является ли символ большой латинской буквой от 'A' до 'Z'.</summary>
    public static bool IsUpperCase(char x) => x is >= 'A' and <= 'Z';

    /// <summary>1.8. Делит ли одно из чисел другое нацело.</summary>
    public static bool IsDivisor(int a, int b)
    {
        return (a != 0 && (long)b % a == 0) || (b != 0 && (long)a % b == 0);
    }

    /// <summary>1.10. Сумма цифр двух чисел из разряда единиц.</summary>
    public static int LastNumSum(int a, int b) => Math.Abs(a % 10) + Math.Abs(b % 10);

    public static void LastNumSumChain(int[] nums)
    {
        int result = nums[0];
        for (int i = 1; i < nums.Length; i++)
        {
            Console.Write($"{result}+{nums[i]} это ");
            result = LastNumSum(result, nums[i]);
            Console.WriteLine(result);
        }

        Console.WriteLine($"Итого {result}");
    }

    /// <summary>2.2. Безопасное деление: при делении на 0 возвращается 0.</summary>
    public static double SafeDiv(int x, int y) => y == 0 ? 0 : (double)x / y;

    /// <summary>2.4. Строка со знаком сравнения.</summary>
    public static string MakeDecision(int x, int y)
    {
        return x.CompareTo(y) switch
        {
            > 0 => $"{x} > {y}",
            < 0 => $"{x} < {y}",
            _ => $"{x} == {y}",
        };
    }

    /// <summary>2.6. Можно ли сложить два числа из трёх и получить третье.</summary>
    public static bool Sum3(int x, int y, int z) => x + y == z || x + z == y || y + z == x;

    /// <summary>2.8. Число и слово «год» / «года» / «лет».</summary>
    public static string Age(int x)
    {
        int lastTwoDigits = Math.Abs(x % 100);
        int lastDigit = lastTwoDigits % 10;

        string word = lastTwoDigits is >= 11 and <= 14
            ? "лет"
            : lastDigit switch
            {
                1 => "год",
                >= 2 and <= 4 => "года",
                _ => "лет",
            };

        return $"{x} {word}";
    }

    /// <summary>2.10. Вывод переданного дня недели и всех последующих (через switch).</summary>
    public static void PrintDays(string? day)
    {
        switch (day?.Trim().ToLowerInvariant())
        {
            case "понедельник":
                Console.WriteLine("понедельник");
                goto case "вторник";
            case "вторник":
                Console.WriteLine("вторник");
                goto case "среда";
            case "среда":
                Console.WriteLine("среда");
                goto case "четверг";
            case "четверг":
                Console.WriteLine("четверг");
                goto case "пятница";
            case "пятница":
                Console.WriteLine("пятница");
                goto case "суббота";
            case "суббота":
                Console.WriteLine("суббота");
                goto case "воскресенье";
            case "воскресенье":
                Console.WriteLine("воскресенье");
                break;
            default:
                Console.WriteLine("это не день недели");
                break;
        }
    }

    /// <summary>3.2. Числа от x до 0 через пробел.</summary>
    public static string ReverseListNums(int x)
    {
        var sb = new StringBuilder();
        for (int i = x; i >= 0; i--)
        {
            if (sb.Length > 0)
            {
                sb.Append(' ');
            }

            sb.Append(i);
        }

        return sb.ToString();
    }

    /// <summary>3.4. Возведение x в неотрицательную степень y умножением.</summary>
    public static int Pow(int x, int y)
    {
        if (y < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(y), "Степень должна быть неотрицательной.");
        }

        int result = 1;

        checked
        {
            for (int i = 0; i < y; i++)
            {
                result *= x;
            }
        }

        return result;
    }

    /// <summary>3.6. Одинаковы ли все цифры числа.</summary>
    public static bool EqualNum(int x)
    {
        long number = Math.Abs((long)x);
        long digit = number % 10;

        while (number > 0)
        {
            if (number % 10 != digit)
            {
                return false;
            }

            number /= 10;
        }

        return true;
    }

    /// <summary>3.8. Левый треугольник из символов '*'.</summary>
    public static void LeftTriangle(int x)
    {
        for (int row = 1; row <= x; row++)
        {
            Console.WriteLine(new string('*', row));
        }
    }

    /// <summary>3.10. Игра «Угадайка»: число от 0 до 9, подсчёт попыток.</summary>
    public static void GuessGame()
    {
        int secret = Random.Shared.Next(0, 10);
        int attempts = 0;
        bool isGuessed = false;

        Console.WriteLine("Введите число от 0 до 9:");
        while (!isGuessed)
        {
            string? line = Console.ReadLine();

            if (!int.TryParse(line, out int number) || number is < 0 or > 9)
            {
                Console.WriteLine("Ошибка ввода! Введите целое число от 0 до 9:");
                continue;
            }

            attempts++;
            if (number == secret)
            {
                isGuessed = true;
                Console.WriteLine("Вы угадали!");
            }
            else
            {
                Console.WriteLine("Вы не угадали, введите число от 0 до 9:");
            }
        }

        Console.WriteLine($"Вы отгадали число за {attempts} {GetAttemptsWord(attempts)}");
    }

    /// <summary>4.2. Индекс последнего вхождения x в массив (или -1).</summary>
    public static int FindLast(int[] arr, int x)
    {
        for (int i = arr.Length - 1; i >= 0; i--)
        {
            if (arr[i] == x)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>4.4. Новый массив с вставленным значением x в позицию pos.</summary>
    public static int[] Add(int[] arr, int x, int pos)
    {
        if (pos < 0 || pos > arr.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(pos), "Позиция вне допустимого диапазона.");
        }

        var result = new int[arr.Length + 1];
        for (int i = 0; i < pos; i++)
        {
            result[i] = arr[i];
        }

        result[pos] = x;
        for (int i = pos; i < arr.Length; i++)
        {
            result[i + 1] = arr[i];
        }

        return result;
    }

    /// <summary>4.6. Реверс массива «на месте».</summary>
    public static void Reverse(int[] arr)
    {
        for (int i = 0; i < arr.Length / 2; i++)
        {
            int j = arr.Length - 1 - i;
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
    }

    /// <summary>4.8. Объединение двух массивов в новый.</summary>
    public static int[] Concat(int[] arr1, int[] arr2)
    {
        var result = new int[arr1.Length + arr2.Length];
        for (int i = 0; i < arr1.Length; i++)
        {
            result[i] = arr1[i];
        }

        for (int i = 0; i < arr2.Length; i++)
        {
            result[arr1.Length + i] = arr2[i];
        }

        return result;
    }

    /// <summary>4.10. Новый массив без отрицательных элементов.</summary>
    public static int[] DeleteNegative(int[] arr)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] >= 0)
            {
                count++;
            }
        }

        var result = new int[count];
        int index = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] >= 0)
            {
                result[index] = arr[i];
                index++;
            }
        }

        return result;
    }

    /// <summary>Склонение слова «попытка» для числа n.</summary>
    private static string GetAttemptsWord(int n)
    {
        int lastTwoDigits = n % 100;
        int lastDigit = n % 10;

        return lastTwoDigits is >= 11 and <= 14
            ? "попыток"
            : lastDigit switch
            {
                1 => "попытку",
                >= 2 and <= 4 => "попытки",
                _ => "попыток",
            };
    }
}
