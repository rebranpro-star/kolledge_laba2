using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Task2
{
    public static void Run()
    {
        string[] lines = File.ReadAllLines("table.csv");

        foreach (string line in lines)
        {
            Console.WriteLine(line.Replace(";", "\t"));
        }
    }
}
