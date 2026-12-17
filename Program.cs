using System.Collections. Generic;
using System.Linq.Expressions;
int count = ReadCount();
List<int> scores = new List<int>();
int errors = 0;

while (scores.Count < count)
{
    try
    {
        Console.Write($"Результат {scores.Count + 1}: ");
        int score = int.Parse(Console.ReadLine() ?? "");
        AddScore(scores, score);
        Console.WriteLine("Результат сохранен");
    }
    catch (FormatException)
    {
        errors++;
        Console.WriteLine("Ошибка: введите целое число");
    }
    catch (OverflowException)
    {
        errors++;
        Console.WriteLine("Ошибка: число вне диапазона int");
    }
    catch (ArgumentOutOfRangeException)
    {
        errors++;
        Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
    }
    finally
    {
        Console.WriteLine("Попытка ввода завершена");
    }
}

Console.WriteLine();
Console.WriteLine("   >>> Итоги ввода <<<  ");
Console.WriteLine();
Console.WriteLine($"Сохранено результатов: {scores.Count}");
Console.WriteLine($"Ошибок ввода результатов: {errors}");
Console.WriteLine("Результаты:");

int sum = SumScores(scores);
if(scores.Count == 0)
{
    Console.WriteLine("Список пуст");
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine("Среднее не вычисляется: список пуст");
}
else
{
    for (int i = 0; i < scores.Count; i++)
    {
        Console.WriteLine($"{i}: {scores[i]}");
    }
    Console.WriteLine($"Сумма: {sum}");
    double average = (double)sum / scores.Count;
    Console.WriteLine($"Среднее значение: {average}");
}

Console.WriteLine();
Console.WriteLine("Введите индекс результата : ");
try
{
    int index = int.Parse(Console.ReadLine() ?? "");
    int value = GetScoreAt(scores, index);
    Console.WriteLine($"Результат с индексом {index}: {value}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число вне диапазона int");
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Недопустимый индекс");
}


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
//Метод
int SumScores(List<int> scores)
{
    int total = 0;
    for (int i = 0; i < scores.Count; i++)
    {
        total += scores[i];
    }
    return total;
}

int GetScoreAt(List<int> scores, int index)
{
    if (index < 0 || index >= scores.Count)
    {
        throw new ArgumentOutOfRangeException(nameof(index));
    }
    else
    {
        return scores[index];
    }
}