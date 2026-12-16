// --- Шаг 1: if (порог допуска 21 год) ---
Console.WriteLine("=== Шаг 1 ===");
int ageStep1 = 20;
if (ageStep1 >= 21)
{
    Console.WriteLine("Доступ разрешён");
}
Console.WriteLine("Программа продолжает работу");

// --- Шаг 2: if-else (сколько лет ждать до 18) ---
Console.WriteLine("\n=== Шаг 2 ===");
int ageStep2 = 15;
if (ageStep2 >= 18)
{
    Console.WriteLine("Доступ разрешён");
}
else
{
    Console.WriteLine("Доступ запрещён");
    Console.WriteLine($"До совершеннолетия осталось ждать лет: {18 - ageStep2}");
}
