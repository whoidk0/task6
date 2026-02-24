using System;
using System.Windows.Forms;

namespace task6
{
    public partial class Form1 : Form
    {
        // Массив для хранения 10 чисел
        private int[] numbers = new int[10];
        private int currentIndex = 0; // Счетчик введенных чисел

        public Form1()
        {
            InitializeComponent();
        }

        // Добавление числа в массив
        private void add_Click(object sender, EventArgs e)
        {
            // Проверяем, не ввели ли уже 10 чисел
            if (currentIndex >= 10)
            {
                MessageBox.Show("Уже введено 10 чисел! Нажмите 'Подсчитать'", "Внимание");
                textBox1.Clear();
                return;
            }

            // Проверяем, что введено целое число
            if (!int.TryParse(textBox1.Text, out int number))
            {
                MessageBox.Show("Пожалуйста, введите целое число!", "Ошибка");
                textBox1.Clear();
                return;
            }

            // Добавляем число в массив
            numbers[currentIndex] = number;

            // Показываем число в списке
            listBox1.Items.Add($"Число {currentIndex + 1}: {number}");

            // Увеличиваем счетчик
            currentIndex++;

            // Очищаем поле ввода
            textBox1.Clear();

            // Устанавливаем фокус на поле ввода для следующего числа
            textBox1.Focus();
        }

        // Подсчет количества вхождений каждого числа
        private void count_Click(object sender, EventArgs e)
        {
            // Проверяем, что введено ровно 10 чисел
            if (currentIndex < 10)
            {
                MessageBox.Show($"Введено только {currentIndex} чисел из 10!", "Внимание");
                return;
            }

            // Очищаем поле результата
            richTextBox1.Clear();

            // Массив для отметки уже посчитанных чисел
            bool[] counted = new bool[10];

            // Проходим по всем числам массива
            for (int i = 0; i < numbers.Length; i++)
            {
                // Если число уже посчитано, пропускаем его
                if (counted[i])
                    continue;

                int count = 1; // Начинаем с 1 (текущее число)

                // Считаем сколько раз число встречается дальше
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        count++;
                        counted[j] = true; // Отмечаем, что это число уже посчитано
                    }
                }

                // Выводим результат
                richTextBox1.AppendText($"Число {numbers[i]} встречается {count} раз(а)\n");
            }
        }

        // Эти методы можно оставить пустыми, они не используются
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}