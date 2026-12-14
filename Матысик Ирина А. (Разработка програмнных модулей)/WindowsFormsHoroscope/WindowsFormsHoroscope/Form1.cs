using System;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsHoroscope
{
    public partial class FormDate : Form
    {
        DateTime currentDay = DateTime.MinValue;
        DateTime birthDay;
        public FormDate()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            currentDay = DateTime.Now;
            Label_Current_Date.Text = currentDay.ToLongDateString();
        }

        private void Image_1_Click(object sender, EventArgs e)
        {

        }

        private void buttonHoroscope_Click(object sender, EventArgs e)
        {
            birthDay = this.dateTimePickerBirthdays.Value;
            StringBuilder sb = new StringBuilder();
            sb.Clear();

            switch (birthDay.DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    sb.AppendLine("Вы родились в воскресенье");
                    break;

                case DayOfWeek.Friday:
                    sb.AppendLine("Вы родились в пятницу");
                    break;

                case DayOfWeek.Monday:
                    sb.AppendLine("Вы родились в понидельник");
                    break;

                case DayOfWeek.Tuesday:
                    sb.AppendLine("Вы родились во вторник");
                    break;

                case DayOfWeek.Saturday:
                    sb.AppendLine("Вы родились в суботу");
                    break;

                case DayOfWeek.Wednesday:
                    sb.AppendLine("Вы родились в среду");
                    break;

                case DayOfWeek.Thursday:
                    sb.AppendLine("Вы родились в четверг");
                    break;
            }

            int year = birthDay.Year;
            if (DateTime.IsLeapYear(year))
            {
                sb.AppendLine("Вы родились в високосный год");
            }
            else
            {
                sb.AppendLine("Вы родились в не високосный год");
            }

            long ticks = currentDay.Ticks - birthDay.Ticks;
            DateTime delta = new DateTime(ticks);
            sb.AppendLine($"Вы прожили {delta.Year - 1}г {delta.Month - 1}м {delta.Day}дней");

            int month = birthDay.Month;
            int day = birthDay.Day;

            DateTime dateBirthInYear = new DateTime(currentDay.Year, month, day);
            sb.AppendLine($"Дата Вашего рождения в этом году {dateBirthInYear.ToLongDateString()}");

            int result = DateTime.Compare(dateBirthInYear, currentDay);
            if (result < 0) sb.AppendLine($"День рождение уже был {(currentDay - dateBirthInYear).Days}");
            else if (result == 0) sb.AppendLine("День рождение сегодня");
            else sb.AppendLine($"День рождение через {currentDay - dateBirthInYear}дней");

            int[,] date_zodiak = {
            {22, 19},

            };

            textBoxInformation.Text = sb.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
