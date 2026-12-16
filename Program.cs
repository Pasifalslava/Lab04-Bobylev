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

// --- Шаг 3: else if (добавлена категория Пенсионер >= 60) ---
Console.WriteLine("\n=== Шаг 3 ===");
int ageStep3 = 65;
if (ageStep3 < 13)
{
    Console.WriteLine("Ребёнок");
}
else if (ageStep3 < 18)
{
    Console.WriteLine("Подросток");
}
else if (ageStep3 < 60)
{
    Console.WriteLine("Взрослый");
}
else
{
    Console.WriteLine("Пенсионер");
}

// --- Шаг 4: Логические операторы (рост >= 1.5 ИЛИ сопровождение взрослого) ---
Console.WriteLine("\n=== Шаг 4 ===");
int ageStep4 = 16;
double height = 1.4;
bool hasAdult = true;

if (ageStep4 >= 14 && (height >= 1.5 || hasAdult))
{
    Console.WriteLine("Можно кататься");
}
else
{
    Console.WriteLine("Пока нельзя");
}

// --- Шаг 5: Знакомство со switch и тернарным оператором ---
Console.WriteLine("\n=== Шаг 5 ===");
int day = 2;
string dayName;
switch (day)
{
    case 1:
        dayName = "Понедельник";
        break;
    case 2:
        dayName = "Вторник";
        break;
    default:
        dayName = "Другой день";
        break;
}
Console.WriteLine($"День недели: {dayName}");

int numberCheck = 7;
string parityResult = (numberCheck % 2 == 0) ? "чётное" : "нечётное";
Console.WriteLine($"Число {numberCheck} — {parityResult}");

//самостоятельная работа 
// --- Самостоятельная задача А: Чётное или нечётное ---
Console.WriteLine("\n=== Самостоятельная задача А ===");
Console.Write("Введите целое число: ");
int userNum = int.Parse(Console.ReadLine()!);
if (userNum % 2 == 0)
{
    Console.WriteLine("Число чётное");
}
else
{
    Console.WriteLine("Число нечётное");
}

// --- Самостоятельная задача Б: Оценка словами ---
Console.WriteLine("\n=== Самостоятельная задача Б ===");
Console.Write("Введите оценку (от 2 до 5): ");
int grade = int.Parse(Console.ReadLine()!);
switch (grade)
{
    case 5:
        Console.WriteLine("Отлично");
        break;
    case 4:
        Console.WriteLine("Хорошо");
        break;
    case 3:
        Console.WriteLine("Удовлетворительно");
        break;
    case 2:
        Console.WriteLine("Неудовлетворительно");
        break;
    default:
        Console.WriteLine("Неверная оценка");
        break;
}
