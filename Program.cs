using System.Collections. Generic;

try
{
    Console.Write("Делимое:");
    int first = int.Parse(Console.ReadLine() ?? "");

    Console.Write("Делитель: ");
    int second = int.Parse(Console.ReadLine() ?? "");

    int result = first / second;
    Console.WriteLine($"Результат: {result}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число или результат вне диапазона int");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Ошибка: деление на ноль");
}
Console.WriteLine();
//Проверка
List<int> testScores = new List<int>();
try
{
    AddScore(testScores, 0);
}
catch (ArgumentOutOfRangeException) 
{
    Console.WriteLine("Ошибка: 0");
}
try
{
    AddScore(testScores, 100);
}
catch (ArgumentOutOfRangeException) 
{
    Console.WriteLine("Ошибка: 100");
}
try
{
    AddScore(testScores, -1);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Ошибка: -1 вне диапазона");
}
try
{
    AddScore(testScores,101);
}
catch (ArgumentOutOfRangeException) 
{
    Console.WriteLine("Ошибка: 101 вне диапазона");
}
Console.WriteLine($"Сохранено результатов: {testScores.Count}");
Console.WriteLine();
//Временный запуск
try
{
    Console.WriteLine("Введите целое число: ");
    int number = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"Число: {number}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число вне диапазона int ");
}
finally
{
    Console.WriteLine("Попытка ввода завершена");
}

Console.WriteLine();
Console.Write("Введите целое число: ");
string input = Console.ReadLine() ?? "";
if (int.TryParse(input, out int number1))
{
    Console.WriteLine($"Число: {number1}");
}
else
{
    Console.WriteLine("Не удалось прочитать целое число");
}
//Проверка
int count = ReadCount();
Console.WriteLine($"Возвращено значение {count}");



//метод
void AddScore(List<int> scores, int score)
{ 
    if (score < 0 || score > 100)
    {
        throw new ArgumentOutOfRangeException(nameof(score), "Результат должен быть от 0 до 100");
    }
    scores.Add(score);
}

//метод
int ReadCount()
{
    while (true)
    {
        Console.WriteLine("Сколько результатов сохранить (0-10): ");
        string input = Console.ReadLine() ?? "";
        if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
        {
            return count;
        }
        Console.WriteLine("Введите целое число от 0 до 10");
    }
}
