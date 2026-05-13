using MathLibrary;
using System;
using System.Text;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Створення масиву об'єктів з різними сценаріями (нормальні та помилкові)
            ExpressionEvaluator[] expressions = new ExpressionEvaluator[]
            {
                new ExpressionEvaluator(1, 11, 2),     // Нормальні дані
                new ExpressionEvaluator(1, 0, 2),      // Помилка логарифма (b - 1 < 0)
                new ExpressionEvaluator(1, 11, 0),     // Помилка ділення на c=0
                new ExpressionEvaluator(-2.75, 11, 2)  // Помилка ділення на знаменник=0
            };

            for (int i = 0; i < expressions.Length; i++)
            {
                Console.WriteLine($"\n--- Об'єкт {i + 1} ---");
                Console.WriteLine($"a = {expressions[i].A}, b = {expressions[i].B}, c = {expressions[i].C}");

                try
                {
                    // Блок try для обробки винятків
                    double result = expressions[i].Calculate();
                    Console.WriteLine($"Результат обчислення: {result}");
                }
                catch (ArgumentException ex) // Обробка винятку з MathHelper
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Помилка аргументу: {ex.Message}");
                    Console.ResetColor();
                }
                catch (DivideByZeroException ex) // Обробка ділення на нуль
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Математична помилка: {ex.Message}");
                    Console.ResetColor();
                }
                catch (Exception ex) // Загальний перехоплювач
                {
                    Console.WriteLine($"Невідома помилка: {ex.Message}");
                }
            }
            Console.ReadLine();
        }
    }
}