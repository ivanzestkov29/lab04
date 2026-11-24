// int age = 20;
// if (age >= 18) {
//     Console.WriteLine("Доступ разрешён");
// }
// Console.WriteLine("Программаа продолжает работу");

// int age = 15;
// if (age >= 18){
//     Console.WriteLine("Доступ разрешён");
// }  else {
//     Console.WriteLine("Доступ запрещён");  
//     Console.WriteLine($"Осталось ждать до совершеннолетия {18 - age} лет");
// }

// int age = 65;
// if (age < 13)
// {
//     Console.WriteLine("Ребёнок");
// }  else if (age < 18) {
//     Console.WriteLine("Подросток");
// }  else if (age < 60) {
//     Console.WriteLine("Взрослый");    
// }  else {
//     Console.WriteLine("Пенсионер");
// }


int age = 16;
double height = 1.4;
bool adult = true;
if ((age >= 14 && height >=1.5) || (height < 1.5 && adult)) {
    Console.WriteLine("Можно кататься");    
} else {
    Console.WriteLine("Пока нельзя");
}


