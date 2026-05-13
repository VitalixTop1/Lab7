#ifndef MATHLIBRARY_H
#define MATHLIBRARY_H

#include <stdexcept>
#include <string>

// Окремий клас для оцінки "відмінно"
class MathHelper {
public:
    static double CalculateLog10(double value);
};

class ExpressionEvaluator {
private:
    double a;
    double b;
    double c;

public:
    ExpressionEvaluator(double a, double b, double c);

    void setA(double a);
    void setB(double b);
    void setC(double c);

    double getA() const;
    double getB() const;
    double getC() const;

    double Calculate() const;
};

#endif