/*
C# for Grandchildren: educational console application
*/
using System;
using System.Drawing;

using static System.Console;

namespace ConsoleLibrary
{
    public static class ConsoleIO
    {
        const string inputErrorMessage = "Некорректный ввод.\n";

        public static string ReadText(string prompt)
        {
            Write(prompt);
            return ReadLine();
        }

        public static int ReadInteger(string prompt)
        {
            string input = ReadText(prompt);
            bool result = int.TryParse(input, out int number);
            while(!result)
            {
                input = ReadText($"{inputErrorMessage}{prompt}");
                result = int.TryParse(input, out number);
            }
            return number;
        }

        public static double ReadDouble(string prompt)
        {
            string input = ReadText(prompt);
            bool result = double.TryParse(input, out double number);
            while(!result)
            {
                input = ReadText($"{inputErrorMessage}{prompt}");
                result = double.TryParse(input, out number);
            }
            return number;
        }

        public static PointF ReadPointF(string prompt)
        {
            WriteLine(prompt);
            PointF point = new PointF();
            point.X = (float)ReadDouble("X: ");
            point.Y = (float)ReadDouble("Y: ");
            return point;
        }

    }
}
