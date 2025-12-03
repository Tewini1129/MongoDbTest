using System;
using System.Collections.Generic;
using System.Text;

namespace MongoDbTest
{
    public class FunMenu
    {

        public ConsoleKey SelectedKey { get; set; }
        public int SelectedIndex { get; set; }
        public List<string> Options { get; set; }
        public string Prompt { get; set; }

        public FunMenu(List<string> options, string prompt)
        {
            Options = options;
            Prompt = prompt;
            SelectedIndex = 0;
        }


        public void Run()
        {
            do
            {

                Console.Clear();
                Display();
                ConsoleKeyInfo Key = Console.ReadKey();
                SelectedKey = Key.Key;
                if ((SelectedKey == ConsoleKey.DownArrow) && (SelectedIndex < Options.Count-1))
                {
                    SelectedIndex++;
                }
                else if ((SelectedKey == ConsoleKey.UpArrow) && (SelectedIndex > 0))
                {
                    SelectedIndex--;
                }
            } while (SelectedKey != ConsoleKey.Enter);
        }

        public void Display()
        {
            foreach(var o in Options)
            {
                if (Options.IndexOf(o) == SelectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"-> {o} <-");
                    Console.ResetColor();

                }
                else
                {
                    Console.WriteLine($"   {o}");
                }
            }
        }
    }
}
