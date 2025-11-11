using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace InfoAboutLnk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите путь: ");
            string path = Console.ReadLine();
            string[] files = Directory.GetFiles(path, "*.lnk");

            string pathSave = @"C:\Users\mihal\Desktop\4.txt";
            string text;
            foreach (string currFile in files)
            {
                FileInfo fileInfo = new FileInfo(currFile);

                InfoClass infclass = new InfoClass
                {
                    Name = Path.GetFileName(currFile),
                    Path = currFile,
                    CreationDate = fileInfo.CreationTime,
                    Size = fileInfo.Length
                };
                Console.WriteLine($"Имя: {infclass.Name}\n Путь: {infclass.Path}\n Дата создания: {infclass.CreationDate.ToShortDateString()}\n Размер: {infclass.Size}");
                text = $"Имя: {infclass.Name}\n Путь: {infclass.Path}\n Дата создания: {infclass.CreationDate.ToShortDateString()}\n Размер: {infclass.Size}\n\n";
                File.AppendAllText(pathSave, text);
            }
            Console.ReadKey();
        }
    }

    public class InfoClass
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public DateTime CreationDate { get; set; }
        public long Size { get; set; }
    }
}

