using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Task1
{
    public static void Run()
    {
        Console.WriteLine("Количество контактов:");
        uint n = uint.Parse(Console.ReadLine());

        StreamWriter file = new StreamWriter("contacts.csv", false, new UTF8Encoding(true));
        file.WriteLine("name;contact");

        for (int i = 0; i < n; i++)
        {
            Console.Write("Имя: ");
            string name = Console.ReadLine();

            Console.Write("Контакт: ");
            string contact = Console.ReadLine();

            file.WriteLine(name + ";" + contact);
        }

        file.Close();
        Console.WriteLine("Готово!");
    }
}
