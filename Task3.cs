using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Task3
{
    public static void Run()
    {
        Console.Write("Имя исходного файла .csv: ");
        string oldFile = Console.ReadLine();

        Console.Write("Новая кодировка (utf-8, utf-16, ...): ");
        string encName = Console.ReadLine();

        Console.Write("Новый разделитель (например, , или |): ");
        string newSep = Console.ReadLine();

        Console.Write("Имя нового файла .csv: ");
        string newFile = Console.ReadLine();

        string text = File.ReadAllText(oldFile);

        text = text.Replace(";", newSep);

        Encoding enc = Encoding.GetEncoding(encName);
        File.WriteAllText(newFile, text, enc);

        Console.WriteLine("Файл перезаписан");
    }
}
