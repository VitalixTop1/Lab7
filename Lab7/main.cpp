#include <iostream>
#include <vector>
#include "MathLibrary.h"
#include <windows.h>

int main() {

    SetConsoleOutputCP(65001);
    SetConsoleCP(65001);

    // Створення масиву об'єктів для тестування механізму винятків
    std::vector<ExpressionEvaluator> expressions = {
        ExpressionEvaluator(1, 11, 2),     // Нормальні дані
        ExpressionEvaluator(1, 0, 2),      // Помилка: b - 1 < 0
        ExpressionEvaluator(1, 11, 0),     // Помилка: c = 0
        ExpressionEvaluator(-2.75, 11, 2)  // Помилка: знаменник = 0
    };

    for (size_t i = 0; i < expressions.size(); ++i) {
        std::cout << "\n--- Об'єкт " << (i + 1) << " ---" << std::endl;
        std::cout << "a = " << expressions[i].getA()
            << ", b = " << expressions[i].getB()
            << ", c = " << expressions[i].getC() << std::endl;

        try {
            double result = expressions[i].Calculate();
            std::cout << "Результат обчислення: " << result << std::endl;
        }
        catch (const std::invalid_argument& e) {
            std::cerr << "Помилка аргументу: " << e.what() << std::endl;
        }
        catch (const std::overflow_error& e) {
            std::cerr << "Математична помилка: " << e.what() << std::endl;
        }
        catch (const std::exception& e) {
            std::cerr << "Невідома помилка: " << e.what() << std::endl;
        }
    }
    return 0;
}