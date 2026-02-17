using System;

namespace WinFormsPairApp
{
    // --- АБСТРАКТНИЙ БАЗОВИЙ КЛАС ---
    // Визначає загальну структуру для будь-якої пари чисел.
    // Клас є абстрактним, тому створити його екземпляр неможливо — тільки спадкоємців.
    public abstract class Pair
    {
        // Властивості для зберігання двох чисел.
        // Їхній зміст (що таке First, а що Second) визначається в дочірніх класах.
        public double First { get; set; }
        public double Second { get; set; }

        // Конструктор базового класу
        public Pair(double first, double second)
        {
            First = first;
            Second = second;
        }

        // Абстрактні методи.
        // Вони не мають тіла тут, але зобов'язують всі дочірні класи реалізувати
        // додавання, віднімання, множення, ділення та перетворення в рядок.
        public abstract Pair Add(Pair other);
        public abstract Pair Subtract(Pair other);
        public abstract Pair Multiply(Pair other);
        public abstract Pair Divide(Pair other);
        public abstract override string ToString();
    }

    // --- КОМПЛЕКСНІ ЧИСЛА (a + bi) ---
    // Успадковує Pair. Інтерпретація полів:
    // First = Дійсна частина (Real), Second = Уявна частина (Imaginary)
    public class Complex : Pair
    {
        public Complex(double r, double i) : base(r, i) { }

        // Додавання: (a + bi) + (c + di) = (a+c) + (b+d)i
        public override Pair Add(Pair other)
        {
            var b = (Complex)other; // Приведення типу аргументу до Complex
            return new Complex(First + b.First, Second + b.Second);
        }

        // Віднімання: (a + bi) - (c + di) = (a-c) + (b-d)i
        public override Pair Subtract(Pair other)
        {
            var b = (Complex)other;
            return new Complex(First - b.First, Second - b.Second);
        }

        // Множення: (a + bi)(c + di) = (ac - bd) + (ad + bc)i
        public override Pair Multiply(Pair other)
        {
            var b = (Complex)other;
            return new Complex(
                (First * b.First) - (Second * b.Second), // Нова дійсна частина
                (First * b.Second) + (Second * b.First)  // Нова уявна частина
            );
        }

        // Ділення: множення чисельника і знаменника на спряжене число
        public override Pair Divide(Pair other)
        {
            var b = (Complex)other;
            // Знаменник: c^2 + d^2
            double den = (b.First * b.First) + (b.Second * b.Second);

            // Перевірка ділення на нуль
            if (den == 0) throw new DivideByZeroException("Ділення на нуль у комплексних числах.");

            return new Complex(
                ((First * b.First) + (Second * b.Second)) / den, // Дійсна частина
                ((Second * b.First) - (First * b.Second)) / den  // Уявна частина
            );
        }

        // Форматований вивід: наприклад "5 + 3i" або "5 - 2i"
        public override string ToString()
        {
            char sign = Second >= 0 ? '+' : '-';
            return $"{Math.Round(First, 2)} {sign} {Math.Abs(Math.Round(Second, 2))}i";
        }
    }

    // --- НЕЧІТКІ ЧИСЛА (Значення, Похибка) ---
    // Успадковує Pair. Інтерпретація полів:
    // First = Основне значення (x), Second = Абсолютна похибка (e)
    public class FuzzyNumber : Pair
    {
        public FuzzyNumber(double val, double err) : base(val, err) { }

        // Додавання: (x1, e1) + (x2, e2) = (x1+x2, e1+e2)
        // Похибки додаються.
        public override Pair Add(Pair other)
        {
            var b = (FuzzyNumber)other;
            return new FuzzyNumber(First + b.First, Second + b.Second);
        }

        // Віднімання: (x1, e1) - (x2, e2) = (x1-x2, e1+e2)
        // Значення віднімаються, але ПОХИБКИ все одно ДОДАЮТЬСЯ (невизначеність зростає).
        public override Pair Subtract(Pair other)
        {
            var b = (FuzzyNumber)other;
            return new FuzzyNumber(First - b.First, Second + b.Second);
        }

        // Множення (наближена формула похибок):
        // Нове значення = x1 * x2
        // Нова похибка = |x1|*e2 + |x2|*e1
        public override Pair Multiply(Pair other)
        {
            var b = (FuzzyNumber)other;
            double val = First * b.First;
            double err = (Math.Abs(First) * b.Second) + (Math.Abs(b.First) * Second);
            return new FuzzyNumber(val, err);
        }

        // Ділення (наближена формула похибок):
        // Нове значення = x1 / x2
        // Нова похибка = (|x2|*e1 + |x1|*e2) / x2^2
        public override Pair Divide(Pair other)
        {
            var b = (FuzzyNumber)other;
            if (b.First == 0) throw new DivideByZeroException("Основне значення дільника дорівнює 0.");

            double val = First / b.First;
            double err = ((Math.Abs(b.First) * Second) + (Math.Abs(First) * b.Second)) / (b.First * b.First);
            return new FuzzyNumber(val, err);
        }

        // Форматований вивід: наприклад "(10 ± 0.5)"
        public override string ToString()
        {
            return $"({Math.Round(First, 2)} ± {Math.Round(Second, 2)})";
        }
    }
}