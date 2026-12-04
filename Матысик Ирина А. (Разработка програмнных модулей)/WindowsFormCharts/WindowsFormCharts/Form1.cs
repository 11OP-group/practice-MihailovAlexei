using System;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormCharts
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Строит график функции
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonGraf_Click(object sender, EventArgs e)
        {
            //Описать необходимые величины
            int i;
            double a = 0, b = 10, h = 0.1, x, y;
            double k1, k2, k3, k4;
            string temp;

            #region Получить входные данные от пользователя

            //Валидация левой границы
            temp = textBoxA.Text;

            try
            {
                a = Convert.ToDouble(temp);
            }
            catch
            {
                temp = textBoxB.Text;
                MessageBox.Show("Вы ввели некоретное значение a. Повторите вход", "Обработка ошибки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxA.Text = "0";
            }
            //Валидация правой границы
            temp = textBoxB.Text;
            if (!double.TryParse(temp, out b))
            {
                MessageBox.Show("Вы ввели некоретное значение b. Повторите вход", "Обработка ошибки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxB.Text = "10";
            }
            //Валидация шага
            temp = textBoxH.Text;
            if (!double.TryParse(temp, out h))
            {
                MessageBox.Show("Вы ввели некоретное значение h. Повторите вход", "Обработка ошибки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxH.Text = "0,1";
            }

            #endregion

            #region Подготовительные действия

            x = a;
            i = 1;
            k1 = Convert.ToDouble(textBoxK1.Text);
            k2 = Convert.ToDouble(textBoxK2.Text);
            k3 = Convert.ToDouble(textBoxK3.Text);
            k4 = Convert.ToDouble(textBoxK4.Text);

            chartGraf.Series[0].Points.Clear();
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Clear();
            stringBuilder.AppendLine("\t" + 'X' + "\t" + 'Y');

            #endregion

            #region Построение графика

            labelGraf.Text = $"e^sin(x)-{k1}cos({k2}x)+sin(({k3}x-п)/{k4})^5";

            while (x<=b)
            {
                y = Math.Pow(Math.E, Math.Sin(x)) - k1 * Math.Cos(k2 * x) + Math.Pow(Math.Sin((k3 * x - Math.PI) / k4), 5);
                chartGraf.Series[0].Points.AddXY(x, y);
                stringBuilder.AppendLine(i.ToString("F0") + ":\t" + x.ToString("F2") + ";\t" + y.ToString("F4"));
                x += h;
                i++;
            }
            textBoxCoordinates.Text = stringBuilder.ToString();
            #endregion
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg";
                sfd.FileName = "graphics.png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var format = sfd.FilterIndex == 1
                        ? ChartImageFormat.Png
                        : ChartImageFormat.Jpeg;

                    chartGraf.SaveImage(sfd.FileName, format);
                }
            }
        }
    }
}
