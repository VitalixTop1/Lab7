#include "MathLibrary.h"
#include <cmath>

double MathHelper::CalculateLog10(double value) {
    if (value <= 0) {
        throw std::invalid_argument("Недопустима операція: аргумент логарифма має бути більшим за 0.");
    }
    return std::log10(value);
}

ExpressionEvaluator::ExpressionEvaluator(double a, double b, double c) : a(a), b(b), c(c) {}

void ExpressionEvaluator::setA(double a) { this->a = a; }
void ExpressionEvaluator::setB(double b) { this->b = b; }
void ExpressionEvaluator::setC(double c) { this->c = c; }

double ExpressionEvaluator::getA() const { return a; }
double ExpressionEvaluator::getB() const { return b; }
double ExpressionEvaluator::getC() const { return c; }

double ExpressionEvaluator::Calculate() const {
    if (c == 0) {
        throw std::overflow_error("Ділення на нуль: операнд 'c' дорівнює 0.");
    }

    // Виклик методу для розрахунку логарифма (завдання на відмінно)
    double logResult = MathHelper::CalculateLog10(b - 1);

    double numerator = 8 * logResult - c;
    double denominator = a * 2 + b / c;

    if (denominator == 0) {
        throw std::overflow_error("Ділення на нуль: загальний знаменник (a * 2 + b / c) дорівнює 0.");
    }

    return numerator / denominator;
}