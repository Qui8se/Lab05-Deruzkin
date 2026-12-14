// Шаг 1

// int dayNumber = 5;

// switch (dayNumber)
// {
//     case 5 or 6 or 7: Console.WriteLine("Выходной"); break;
//     default: Console.WriteLine("Будний"); break;
// }




// Шаг 2

// int score = 70;

// switch (score)
// {
//     case >= 0 and < 40:
//         Console.WriteLine("Неудовлетворительно");
//         break;
//     case >= 40 and < 60:
//         Console.WriteLine("Удовлетворительно");
//         break;
//     case >= 60 and < 80:
//         Console.WriteLine("Хорошо");
//         break;
//     case >= 80 and <= 100:
//         Console.WriteLine("Отлично");
//         break;
//     default:
//         Console.WriteLine("Некорректный балл");
//         break;
// }



// Шаг 3

// int score = -1;

// string result = score switch 
// {
//     >= 35 => "Очень жарко",
//     >= 25 => "Жарко",
//     >= 15 => "Комфортно",
//     >= 0 => "Прохладно",
//     < 0 => "Мороз"
// };

// Console.WriteLine(result);



// Шаг 4

// string role = "teacher";

// string result = role switch
// {
//     "teacher" => "Доступ преподавателя",
//     "admin" => "Полный доступ",
//     not "admin" or "teacher" => "Ограниченный доступ"
// };

// Console.WriteLine(result);


// int age = 20;
// bool hasTicket = true;

// switch (age)
// {
//     case >= 18:
//         if (hasTicket) {
//             Console.WriteLine("Вход разрешён");
//         } else {
//             Console.WriteLine("Нет билета");
//         }
//         break;
//     default:
//         Console.WriteLine("Возраст не подходит");
//         break;
// }



// Шаг 5

// int level = 2;

// switch (level)
// {
//     case 1:
//         Console.WriteLine("Начальный уровень");
//         break;
//     case 2:
//         Console.WriteLine("Средний уровень");
//         goto case 1;
//     case 3:
//         Console.WriteLine("Продвинутый уровень");
//         break;
// }





// Самостоятельные задания

// Задача А

// int numberMonth = 3;

// switch (numberMonth)
// {
//     case 12 or 1 or 2: Console.WriteLine("Зима"); break;
//     case 3 or 4 or 5: Console.WriteLine("Весна"); break;
//     case 6 or 7 or 8: Console.WriteLine("Лето"); break;
//     case 9 or 10 or 11: Console.WriteLine("Осень"); break;
//     default: Console.WriteLine("Неверный месяц"); break;
// }




// Задача Б

// int age = 65;

// string result = age switch
// {
//     >= 65 => "Пенсионер",
//     >= 18 => "Взрослый",
//     >= 7 => "Подросток",
//     >= 0 => "Ребенок",
//     < 0 => "Ошибка"
// };
// Console.WriteLine(result);



// Индивидуальный вариант

// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname)) {
// Console.WriteLine("Фамилия не введена. Завершение работы.");
// return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
// .OrderBy(_ => rnd.Next())
// .Take(2)
// .OrderBy(x => x)
// .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");





// Вариант 2

// Console.Write("Введите число от 0 до 100: ");
// int score = int.Parse(Console.ReadLine());

// string result = score switch
// {
//     >= 0 and <= 39 => "Неудовлетворительно",
//     >= 40 and <= 59 => "Удовлетворительно",
//     >= 60 and <= 79 => "Хорошо",
//     >= 80 and <= 100 => "Отлично",
//     _ => "Ошибка"
// };

// Console.WriteLine(result);



// Вариант 5

// Console.Write("Введите температуру: ");
// int t = int.Parse(Console.ReadLine());

// string result = t switch
// {
//     < 0 => "Мороз",
//     >= 0 and <= 9 => "Прохладно",
//     >= 10 and <= 19 => "Комфортно",
//     >= 20 and <= 29 => "Тепло",
//     >= 30 => "Жарко"
// };

// Console.WriteLine(result);