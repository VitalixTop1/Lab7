using System;

namespace MathLibrary
{
    // Окремий клас 
    public class MathHelper
    {
        // Метод для розрахунку логарифма з перевіркою параметрів
        public static double CalculateLog10(double value)
        {
            if (value <= 0)
            {
                // Генерація винятку щодо неправильних параметрів
                throw new ArgumentException($"Недопустима операція: аргумент логарифма ({value}) має бути більшим за 0.");
            }
            return Math.Log10(value);
        }
    }

    public class ExpressionEvaluator
    {
        // Інкапсульовані поля
        private double a;
        private double b;
        private double c;

        // Властивості для доступу
        public double A { get { return a; } set { a = value; } }
        public double B { get { return b; } set { b = value; } }
        public double C { get { return c; } set { c = value; } }

        // Конструктор
        public ExpressionEvaluator(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        // Метод розрахунку виразу
        public double Calculate()
        {
            if (c == 0)
            {
                throw new DivideByZeroException("Ділення на нуль: операнд 'c' дорівнює 0.");
            }

            // Виклик методу з іншого класу (може згенерувати ArgumentException)
            double logResult = MathHelper.CalculateLog10(b - 1);

            double numerator = 8 * logResult - c;
            double denominator = a * 2 + b / c;

            if (denominator == 0)
            {
                throw new DivideByZeroException("Ділення на нуль: загальний знаменник (a * 2 + b / c) дорівнює 0.");
            }

            return numerator / denominator;
        }
    }
}