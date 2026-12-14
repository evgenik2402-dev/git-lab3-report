using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("1. Ввести A");
        Console.WriteLine("2. Ввести B");
        Console.WriteLine("3. Сложить A и B");
        Console.WriteLine("4. Вычесть B из A");
        Console.WriteLine("5. Умножить A на B");
        Console.WriteLine("6. Разделить A на B");
        Console.Write("Выбери пункт: ");

        switch (Console.ReadLine())
        {
            case "1": ReadA(); break;
            case "2": ReadB(); break;
            case "3": Add(); break;
            case "4": Subtract(); break;
            case "5": Multiply(); break;
            case "6": Divide(); break;
            default: Console.WriteLine("Введи число от 1 до 6."); break;
        }
    }

    static void ReadA() => Console.WriteLine("Пункт пока не реализован");
    static void ReadB() => Console.WriteLine("Пункт пока не реализован");
    static void Add() => Console.WriteLine("Пункт пока не реализован");
    static void Subtract() => Console.WriteLine("Пункт пока не реализован");
    static void Multiply() => Console.WriteLine("Пункт пока не реализован");
    static void Divide() => Console.WriteLine("Пункт пока не реализован");
}