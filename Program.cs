// int age = 20;
// if (age >= 18) {
//     Console.WriteLine("Доступ разрешён");
// }
// Console.WriteLine("Программаа продолжает работу");

int age = 15;
if (age >= 18){
    Console.WriteLine("Доступ разрешён");
}  else {
    Console.WriteLine("Доступ запрещён");  
    Console.WriteLine($"Осталось ждать до совершеннолетия {18 - age} лет");
}