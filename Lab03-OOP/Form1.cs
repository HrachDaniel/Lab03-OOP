using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsPairApp; // Підключення простору імен, де описані класи Pair, Complex, FuzzyNumber

namespace Lab03_OOP
{
    public partial class Form1 : Form
    {
        // Конструктор форми: ініціалізація компонентів при запуску
        public Form1()
        {
            InitializeComponent();

            // Встановлюємо першу операцію ("+") у списку як вибрану за замовчуванням
            cmbOperation.SelectedIndex = 0;

            // Оновлюємо підписи полів відповідно до вибраного типу числа (за замовчуванням Complex)
            UpdateLabels();
        }

        // Метод для зміни тексту підписів (Label) залежно від вибраного RadioButton
        private void UpdateLabels()
        {
            if (rbComplex.Checked)
            {
                // Якщо обрано комплексні числа
                lblFirstA.Text = "Дійсна част. (Re)";
                lblFirstB.Text = "Уявна част. (Im)";
                lblSecondA.Text = "Дійсна част. (Re)";
                lblSecondB.Text = "Уявна част. (Im)";
            }
            else // rbFuzzy.Checked
            {
                // Якщо обрано нечіткі числа
                lblFirstA.Text = "Значення (x)";
                lblFirstB.Text = "Похибка (e)";
                lblSecondA.Text = "Значення (x)";
                lblSecondB.Text = "Похибка (e)";
            }
        }

        // Подія: Зміна вибору "Комплексні числа". Викликає оновлення підписів.
        private void rbComplex_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabels();
        }

        // Подія: Зміна вибору "Нечіткі числа". Викликає оновлення підписів.
        private void rbFuzzy_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabels();
        }

        // Основна подія: Натискання кнопки "Обчислити"
        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Зчитування даних з текстових полів та конвертація у числа double
                double a1 = double.Parse(txtA1.Text);
                double b1 = double.Parse(txtB1.Text);
                double a2 = double.Parse(txtA2.Text);
                double b2 = double.Parse(txtB2.Text);

                // 2. Створення об'єктів Pair на основі вибору користувача
                // Використовуємо посилання на базовий клас Pair (Поліморфізм)
                Pair p1, p2;

                if (rbComplex.Checked)
                {
                    // Створюємо екземпляри комплексних чисел
                    p1 = new Complex(a1, b1);
                    p2 = new Complex(a2, b2);
                }
                else
                {
                    // Створюємо екземпляри нечітких чисел
                    p1 = new FuzzyNumber(a1, b1);
                    p2 = new FuzzyNumber(a2, b2);
                }

                // 3. Виконання арифметичної операції
                Pair result = null;
                string op = cmbOperation.Text; // Отримуємо символ операції (+, -, *, /)

                switch (op)
                {
                    // Викликаються віртуальні методи відповідного класу (Complex або FuzzyNumber)
                    case "+": result = p1.Add(p2); break;
                    case "-": result = p1.Subtract(p2); break;
                    case "*": result = p1.Multiply(p2); break;
                    case "/": result = p1.Divide(p2); break;
                    default:
                        MessageBox.Show("Оберіть операцію!");
                        return; // Перериваємо виконання, якщо операція не обрана
                }

                // 4. Вивід результату
                // Метод ToString() викликається поліморфно:
                // для Complex виведе "a + bi", для FuzzyNumber виведе "(x ± e)"
                lblResult.Text = "Результат: " + result.ToString();
            }
            catch (FormatException)
            {
                // Помилка виникає, якщо введено текст замість числа або поле пусте
                MessageBox.Show("Будь ласка, введіть коректні числа (використовуйте кому для дробів).");
            }
            catch (DivideByZeroException ex)
            {
                // Помилка ділення на нуль (обробляється в класах Complex/FuzzyNumber)
                MessageBox.Show("Помилка математики: " + ex.Message);
            }
            catch (Exception ex)
            {
                // Будь-яка інша непередбачена помилка
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        // Подія: Натискання кнопки "Очистити"
        private void btnClear_Click(object sender, EventArgs e)
        {
            // 1. Очищення текстових полів першого числа
            txtA1.Text = "";
            txtB1.Text = "";

            // 2. Очищення текстових полів другого числа
            txtA2.Text = "";
            txtB2.Text = "";

            // 3. Скидання тексту результату до початкового стану
            lblResult.Text = "Результат:";

            // 4. Скидання вибору операції на перший елемент ("+")
            if (cmbOperation.Items.Count > 0)
            {
                cmbOperation.SelectedIndex = 0;
            }

            // 5. Встановлення фокусу (курсору) у перше поле для зручності вводу
            txtA1.Focus();
        }
    }
}