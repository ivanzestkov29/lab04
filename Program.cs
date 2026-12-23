// int age = 20;
// if (age >= 21)
// {
//     Console.WriteLine("Доступ разрешён");
// }
// Console.WriteLine("Программа продолжает работу");

// int age = 15;
// if (age >= 18)
// {
//     Console.WriteLine("Доступ разрешён");
// }
// else
// {
//     Console.WriteLine("Доступ запрещён");
//     Console.WriteLine($"До совершеннолетия осталось лет: {18 - age}");
// }

// int age = 60;
// if (age < 13)
//     Console.WriteLine("Ребёнок");
// else if (age < 18)
//     Console.WriteLine("Подросток");
// else if (age >= 60)
//     Console.WriteLine("Пенсионер");
// else
//     Console.WriteLine("Взрослый");

// int age = 16;
// double height = 1.4;
// bool withAdult = true;
// if ((age >= 14 && height >= 1.5) || (height < 1.5 && withAdult))
//     Console.WriteLine("Можно кататься");
// else
//     Console.WriteLine("Пока нельзя");

// int day = 2;
// switch (day)
// {
//     case 1: Console.WriteLine("Понедельник"); break;
//     case 2: Console.WriteLine("Вторник"); break;
//     default: Console.WriteLine("Другой день"); break;
// }

// int number = 5;
// Console.WriteLine(number % 2 == 0 ? "Чётное" : "Нечётное");

// Console.Write("Введите число: ");
// int number = int.Parse(Console.ReadLine()!);
// if (number % 2 == 0)
//     Console.WriteLine("Чётное");
// else
//     Console.WriteLine("Нечётное");

// Console.Write("Введите оценку: ");
// int grade = int.Parse(Console.ReadLine()!);
// switch (grade)
// {
//     case 5: Console.WriteLine("Отлично"); break;
//     case 4: Console.WriteLine("Хорошо"); break;
//     case 3: Console.WriteLine("Удовлетворительно"); break;
//     case 2: Console.WriteLine("Неудовлетворительно"); break;
//     default: Console.WriteLine("Неверная оценка"); break;
// }

// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname))
// {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

// Вариант 5
// Console.Write("Введите сумму покупки: ");
// double sum = double.Parse(Console.ReadLine()!);

// if (sum > 1000)
//     sum *= 0.9;
// else if (sum > 500)
//     sum *= 0.95;

// Console.WriteLine($"Сумма со скидкой: {sum} руб.");

// Вариант 9
// Console.Write("Игрок 1 (К, Н, Б): ");
// string player1 = Console.ReadLine()!;
// Console.Write("Игрок 2 (К, Н, Б): ");
// string player2 = Console.ReadLine()!;

// if ((player1 != "К" && player1 != "Н" && player1 != "Б") ||
//     (player2 != "К" && player2 != "Н" && player2 != "Б"))
//     Console.WriteLine("Ошибка ввода");
// else if (player1 == player2)
//     Console.WriteLine("Ничья");
// else if ((player1 == "К" && player2 == "Н") ||
//          (player1 == "Н" && player2 == "Б") ||
//          (player1 == "Б" && player2 == "К"))
//     Console.WriteLine("Победил первый игрок");
// else
//     Console.WriteLine("Победил второй игрок");