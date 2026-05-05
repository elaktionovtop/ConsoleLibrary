/*
C# for Grandchildren: educational console application
*/
using System;
using static System.Console;

namespace ConsoleLibrary
{
    public static class ConsoleApp
    {
        const string promptContinue = "Продолжить? (д/н y/n): ";
        const string promptExit = "Для выхода нажми Enter";

        public static void WriteAppTitle(string title)
        {
            WriteLine(title);
            WriteLine(new string('-', title.Length));
            WriteLine();
        }

        public static void Run(Action action)
        {
            while(true)
            {
                action();

                Write(promptContinue);
                string answer = ReadLine()?.ToLower();

                if(answer != "y" && answer != "д")
                    break;

                WriteLine();
            }
        }

        public static void PromptExitApp()
        {
            WriteLine();
            Write("Для выхода нажми Enter");
            ReadLine();
        }
    }
}
