using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MySecondWindowsApp
{
    public partial class Form1 : Form
    {
        // Определение коллекции List<Car>
        List<Car> carCol = new List<Car>();

        // Конструктор
        public Form1()
        {
            InitializeComponent();
            LoadCarData();
        }

        private void LoadCarData()
        {
            // Занесение данных в коллекцию
            carCol.Add(new Car("м152мв134", 5));
            carCol.Add(new Car("м976мм55", 13));
            carCol.Add(new Car("в067ав199", 1));
            carCol.Add(new Car("к133та70", 7));

            // Привязка ListBox2 к коллекции
            listBox2.DisplayMember = "Nomer";
            listBox2.ValueMember = "Age";
            listBox2.DataSource = carCol;

            // Выбор первой строки
            if (carCol.Count > 0)
            {
                listBox2.SelectedIndex = 0;
            }
        }

        // Обработчик события выбора элемента в listBox2
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Car selectedCar = (Car)listBox2.SelectedItem;

            if (selectedCar != null)
            {
                // Вывод возраста в labelAge1
                labelAge1.Text = $"Возраст: {selectedCar.Age} лет";
            }
        }
    }
}
