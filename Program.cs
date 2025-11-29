/*Практическая работа №11

Программирование рекурсий

Задание: 
1. Метод вычисления факториала
2. Метод вычисления ряда Фибоначчи
3. Метод вычисления максимального значения

Все задания выполняем с помощью рекурсии
Отправляем doc(docx) документ со скриншотами( код, успешное выполнение программы). 
Данный документ оформляем в виде отчета. Примеры отчетов есть в ресурсах. С оформлением, подписями, 
по пункта (где, что делали).
*/

//Здание 1. Метод вычисления факториала
Console.WriteLine("Введите число: ");
string index = Console.ReadLine();
uint Fact(uint index)
{
    if (index == 1)
        return 1;
    return Fact(index - 1) * index;
}
Console.WriteLine($"Факториал числа {index} равен {Fact(uint.Parse(index))}");

//Задание 2. Метод вычисления ряда Фибоначчи
Console.WriteLine("Введите номер элемента ряда Фибоначчи: ");
string indexx = Console.ReadLine();

uint Fib(uint indexx)
{
    if (indexx <= 1)
        return indexx;
    return Fib(indexx - 1) + Fib(indexx - 2);
}
Console.WriteLine($"Элемент ряда Фибоначчи под номером {indexx} равен {Fib(uint.Parse(indexx))}");


//Задание 3. Метод вычисления максимального значения
Console.Write("Введите длину массива: ");
string a = Console.ReadLine();
int n = int.Parse(a);
int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    string b = Console.ReadLine();
    arr[i] = int.Parse(b);
    Console.WriteLine($" Элемент массива под номером {i} это {arr[i]} \n");
}
string fullArr = string.Join(" ", arr);
Console.WriteLine($"Введенный массив: {fullArr} \n");

Console.WriteLine(fullArr);
int MaxZnach(int[] arr, int n)
{
    if (n == 1)
        return arr[0];
    return Math.Max(arr[n - 1], MaxZnach(arr, n - 1));
}
Console.WriteLine($"Максимальный элемент массива: {MaxZnach(arr, n)}");
