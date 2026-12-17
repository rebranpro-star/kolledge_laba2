using System;

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введите номер задачи:");
            string num = Console.ReadLine();

            if (num == "1") Task1.Run();
            if (num == "2") Task2.Run();
            if (num == "3") Task3.Run();
        }
    }